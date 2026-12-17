RAJU .NET / ASP.NET CORE SAMPLE FOR DOCKER AND AKS
=================================================

Project files
-------------
Program.cs          ASP.NET Core minimal API
DotnetAksApp.csproj .NET 10 project file
Dockerfile          Multi-stage Docker build
deployment.yaml     AKS Deployment (2 replicas)
service.yaml        Internal ClusterIP Service

API endpoints
-------------
GET /
GET /health
GET /api

1) Run locally (requires .NET 10 SDK)
-------------------------------------
Open PowerShell in this project folder:

dotnet restore
dotnet run --urls http://localhost:8080

Open:
http://localhost:8080
http://localhost:8080/health
http://localhost:8080/api

Stop with Ctrl+C.

2) Build and test Docker image
------------------------------
docker build -t dotnet-aks-app:v1 .
docker run --rm -p 8080:8080 dotnet-aks-app:v1

Open http://localhost:8080/health
Stop with Ctrl+C.

3) Push image to Azure Container Registry
-----------------------------------------
Replace YOUR_ACR_NAME with your ACR resource name (without .azurecr.io).

az login
az acr login --name YOUR_ACR_NAME

docker tag dotnet-aks-app:v1 YOUR_ACR_NAME.azurecr.io/dotnet-aks-app:v1
docker push YOUR_ACR_NAME.azurecr.io/dotnet-aks-app:v1

4) Deploy to AKS using YAML
---------------------------
Make sure the namespace exists:

kubectl create namespace dev

If it already exists, Kubernetes may report AlreadyExists; that is okay.

Edit deployment.yaml and replace:
YOUR_ACR_NAME.azurecr.io/dotnet-aks-app:v1

with your actual ACR image name.

Apply the manifests:

kubectl apply -f deployment.yaml
kubectl apply -f service.yaml

Check resources:

kubectl get pods -n dev
kubectl get deployment -n dev
kubectl get service -n dev
kubectl get endpoints dotnet-service -n dev

5) Test from your computer using port-forward
---------------------------------------------
kubectl port-forward service/dotnet-service 8081:80 -n dev

Open:
http://localhost:8081
http://localhost:8081/health
http://localhost:8081/api

The Service is ClusterIP, so it is reachable inside the cluster. Port-forward
is used here for temporary testing from your computer.

Notes
-----
- The container listens on port 8080.
- The Kubernetes Service listens on port 80 and forwards to container port 8080.
- The Service selector app: dotnet-app must match the Pod label app: dotnet-app.
- Ensure AKS has permission to pull from your ACR (for example, attach ACR
  to AKS or configure the appropriate pull permissions).
- This is a learning sample. For production, add authentication, structured
  logging, configuration/secrets, and production monitoring.
