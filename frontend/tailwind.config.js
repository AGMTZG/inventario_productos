// tailwind.config.js

const flowbite = require("flowbite-react/tailwind");

module.exports = {
  content: [
      './src/**/*.{html,js,jsx,ts,tsx}',
      flowbite.content(),
  ],
  theme: {
    extend: {
      fontFamily: {
        sans: ['Roboto', 'sans-serif !important'],
      },
    },
  },
  plugins: [
    require('@tailwindcss/line-clamp'),
    flowbite.plugin(),
  ],
};

