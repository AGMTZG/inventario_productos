output "cluster_name" {
  description = "Nombre del cluster EKS"
  value       = module.eks.cluster_name
}

output "cluster_endpoint" {
  description = "Endpoint del API server de EKS"
  value       = module.eks.cluster_endpoint
}

output "cluster_certificate_authority" {
  description = "Certificado CA del cluster"
  value       = module.eks.cluster_certificate_authority_data
  sensitive   = true
}

output "configure_kubectl" {
  description = "Comando para configurar kubectl con el cluster"
  value       = "aws eks update-kubeconfig --region ${var.aws_region} --name ${module.eks.cluster_name}"
}

output "vpc_id" {
  description = "ID de la VPC creada"
  value       = module.vpc.vpc_id
}

output "ecr_urls" {
  description = "URLs de los repositorios ECR"
  value       = { for k, v in aws_ecr_repository.app : k => v.repository_url }
}

output "github_actions_role_arn" {
  description = "ARN del rol IAM para GitHub Actions — úsalo en el secret AWS_ROLE_ARN del repo"
  value       = aws_iam_role.github_actions.arn
}
