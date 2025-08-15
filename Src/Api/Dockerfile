# ===== Build =====
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# copy csproj trước để restore theo layer cache
COPY Src/Api//*.csproj ./
RUN dotnet restore

# copy toàn bộ mã nguồn backend
COPY Src/Api/. ./
RUN dotnet publish -c Release -o /app/publish

# ===== Runtime =====
FROM mcr.microsoft.com/dotnet/aspnet:9.0
WORKDIR /app
COPY --from=build /app/publish ./

ENV ASPNETCORE_URLS=http://+:5000
EXPOSE 5000

# ĐẶT TÊN DLL CHO ĐÚNG (khớp với tên project)
ENTRYPOINT ["dotnet", "Api.dll"]