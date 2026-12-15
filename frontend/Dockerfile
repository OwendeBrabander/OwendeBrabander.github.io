# Fase 1: React bouwen met Node.js
FROM node:24-alpine AS build
 
WORKDIR /app
 
# npm-configuratie kopiëren
COPY package.json package-lock.json ./
 
# Benodigde pakketten installeren
RUN npm ci
 
# React-bronbestanden kopiëren
COPY . .
 
# Productiebuild maken
RUN npm run build
 
 
# Fase 2: React aanbieden met Nginx
FROM nginx:stable-alpine AS runtime
 
# Onze Nginx-configuratie toevoegen
COPY nginx.conf /etc/nginx/conf.d/default.conf
 
# Gebouwde React-bestanden kopiëren
COPY --from=build /app/dist /usr/share/nginx/html
 
# Nginx gebruikt poort 80
EXPOSE 80
 
# Nginx op de voorgrond starten
CMD ["nginx", "-g", "daemon off;"]