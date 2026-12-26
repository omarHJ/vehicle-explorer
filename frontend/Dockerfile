# Build the Angular app with Node, then keep only the static files on nginx.
FROM node:24-alpine AS build
WORKDIR /source

# Package files first: Docker reuses the installed packages until one of these changes.
COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build

# This nginx image runs as a non-root user and listens on port 8080.
FROM nginxinc/nginx-unprivileged:1.31-alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=build /source/dist/vehicle-explorer-web/browser /usr/share/nginx/html
