FROM node:20-alpine AS build
WORKDIR /app
COPY Src/Web/package.json Src/Web/package-lock.json* ./
RUN npm i --frozen-lockfile || npm i
COPY Src/Web/. ./
# Allow overriding API base at build time: docker compose sets VITE_API_BASE
ARG VITE_API_BASE
ENV VITE_API_BASE=${VITE_API_BASE}
RUN npm run build

FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
RUN sed -i 's|try_files .*;|try_files $uri /index.html;|g' /etc/nginx/conf.d/default.conf
EXPOSE 80
CMD ["nginx", "-g", "daemon off;"]