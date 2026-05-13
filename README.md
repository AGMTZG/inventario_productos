# Inventario de Productos

Sistema de gestión de inventario multi-tienda con transferencia de stock entre sucursales.

## Stack

| Capa | Tecnología |
|---|---|
| Frontend | React 19 + TypeScript + Tailwind CSS |
| Backend | ASP.NET Core 8 (Web API) |
| Base de datos | SQL Server 2022 |
| Reverse proxy | Nginx |
| Contenedores | Docker / Kubernetes |
| Infraestructura | Terraform + AWS EKS |
| CI/CD | GitHub Actions + OIDC |

## Desarrollo local

### Docker Compose

```bash
docker compose up
```

La aplicación estará disponible en `http://localhost:8080`.

## Kubernetes local (minikube)

### Requisitos

- [minikube](https://minikube.sigs.k8s.io/docs/start/)
- [kubectl](https://kubernetes.io/docs/tasks/tools/)

### Preparar imágenes

```bash
# Apuntar al docker daemon de minikube
eval $(minikube docker-env)

# Buildear las imágenes
docker build -f nginx/Dockerfile-k8s -t inventario_productos-nginx .
docker build -f backend/Dockerfile-prod -t inventario_productos-backend ./backend
docker build -f backend/Dockerfile-ef -t inventario_productos-migrations ./backend
```

### Crear los secrets

```bash
# Copiar los ejemplos y llenar con tus valores
cp k8s/dotnet-connection-secret.example.yaml k8s/dotnet-connection-secret.yaml
cp k8s/sqlserver-secret.example.yaml k8s/sqlserver-secret.yaml
```

Genera los valores en base64:

```bash
echo -n "<connection-string>" | base64 -w 0
echo -n "<sa-password>" | base64 -w 0
```

### Desplegar

```bash
# Secrets y ConfigMaps
kubectl apply -f k8s/dotnet-connection-secret.yaml
kubectl apply -f k8s/sqlserver-secret.yaml
kubectl apply -f k8s/nginx-configmap.yaml

# SQL Server
kubectl apply -f k8s/sqlserver-headless-service.yaml
kubectl apply -f k8s/sqlserver-service.yaml
kubectl apply -f k8s/sqlserver-statefulset.yaml

# Migraciones
kubectl apply -f k8s/migrations-job.yaml

# Backend
kubectl apply -f k8s/backend-service.yaml
kubectl apply -f k8s/backend-deployment.yaml

# Nginx
kubectl apply -f k8s/nginx-service.yaml
kubectl apply -f k8s/nginx-deployment.yaml
```

### Acceder a la app

```bash
minikube service nginx-service
```

## Despliegue en AWS (EKS)

### Requisitos

- [Terraform](https://developer.hashicorp.com/terraform/install) >= 1.7
- [AWS CLI](https://aws.amazon.com/cli/) configurado
- [gh CLI](https://cli.github.com/) (opcional, para configurar el secret de GitHub Actions)

### 1. Provisionar infraestructura

```bash
cd terraform
cp terraform.tfvars.example terraform.tfvars
# Editar terraform.tfvars con tu región, nombre del repo de GitHub, etc.

terraform init
terraform plan
terraform apply
```

### 2. Subir imágenes a ECR

```bash
AWS_ACCOUNT_ID=$(aws sts get-caller-identity --query Account --output text)
AWS_REGION=us-east-1
ECR_BASE="$AWS_ACCOUNT_ID.dkr.ecr.$AWS_REGION.amazonaws.com"

# Autenticar Docker con ECR
aws ecr get-login-password --region $AWS_REGION | \
  docker login --username AWS --password-stdin $ECR_BASE

# Build y push
docker build -f nginx/Dockerfile-k8s \
  -t $ECR_BASE/inventario-productos-nginx:latest .

docker build -f backend/Dockerfile-prod \
  -t $ECR_BASE/inventario-productos-backend:latest ./backend

docker build -f backend/Dockerfile-ef \
  -t $ECR_BASE/inventario-productos-migrations:latest ./backend

docker push $ECR_BASE/inventario-productos-nginx:latest
docker push $ECR_BASE/inventario-productos-backend:latest
docker push $ECR_BASE/inventario-productos-migrations:latest
```

### 3. Configurar kubectl y desplegar

```bash
aws eks update-kubeconfig --region us-east-1 --name inventario-productos-cluster
kubectl apply -f k8s/
```

### 4. Configurar CI/CD

```bash
gh secret set AWS_ROLE_ARN \
  --body "$(terraform output -raw github_actions_role_arn)" \
  --repo <usuario>/inventario-productos
```

A partir de aquí el pipeline de GitHub Actions buildea, sube a ECR y despliega automáticamente en cada push a `main`.

## Tests

```bash
dotnet test backend.Tests/backend.Tests.csproj
```

## Debug SQL Server en Kubernetes

```bash
kubectl run -it sqlclient --image=mcr.microsoft.com/mssql-tools --restart=Never -- bash
/opt/mssql-tools/bin/sqlcmd -S <nombre-servicio> -U sa -P <password>

# Si el contenedor ya existe
kubectl exec -it sqlclient -- /opt/mssql-tools/bin/sqlcmd -S <nombre-servicio> -U sa -P <password>
```
