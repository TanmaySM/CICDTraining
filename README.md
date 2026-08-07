# CI/CD Training API

A small ASP.NET Core Web API used to learn continuous integration, containerization, and continuous delivery through hands-on exercises.

The application stores tasks in memory, provides a health endpoint, has unit and integration tests, and is packaged as a non-root Linux container.

## Technology

- .NET 10 and ASP.NET Core
- xUnit and `WebApplicationFactory`
- Git and GitHub pull requests
- GitHub Actions
- Docker Engine running in WSL
- Docker Compose

## Project structure

```text
.
|-- .github/workflows/ci.yml       # Continuous integration pipeline
|-- CICDTraining.API/              # ASP.NET Core Web API
|-- CICDTraining.API.Tests/        # Unit and integration tests
|-- .dockerignore                  # Files excluded from the image build context
|-- compose.yaml                   # Local container configuration
|-- Dockerfile                     # Multi-stage .NET container build
`-- CICDTraining.slnx              # Solution file
```

## API endpoints

| Method | Endpoint | Result |
|---|---|---|
| `GET` | `/health` | Application health status |
| `GET` | `/version` | Version embedded in the running image |
| `GET` | `/MyTask` | All tasks |
| `GET` | `/MyTask/{taskId}` | One task or `404 Not Found` |
| `POST` | `/MyTask` | Creates a task or returns `409 Conflict` for a duplicate ID |
| `DELETE` | `/MyTask/{taskId}` | Deletes a task or returns `404 Not Found` |

`TaskName` is required and limited to 200 characters. Tasks are held in memory and are lost whenever the application or container restarts.

Example request:

```json
{
  "taskName": "Learn GitHub Actions",
  "dueDate": "2026-08-15T00:00:00Z",
  "isDone": false
}
```

## Prerequisites

- .NET 10 SDK
- Git
- WSL 2
- Docker Engine and Docker Compose installed inside WSL

Verify the tools from PowerShell:

```powershell
dotnet --version
git --version
wsl docker version
wsl docker compose version
```

## Build and test locally

Run these commands from the repository root:

```powershell
dotnet restore CICDTraining.slnx
dotnet build CICDTraining.slnx --configuration Release --no-restore
dotnet test CICDTraining.slnx --configuration Release --no-build
```

Run tests with a TRX report and Cobertura coverage:

```powershell
dotnet test CICDTraining.slnx --configuration Release --collect "XPlat Code Coverage" --logger "trx;LogFileName=test-results.trx" --results-directory TestResults
```

The test suite covers the in-memory store, controller responses, duplicate task IDs, and the `/health` HTTP endpoint.

## Run without a container

```powershell
dotnet run --project CICDTraining.API/CICDTraining.API.csproj
```

Use the HTTP or HTTPS address printed in the terminal, then request `/health`.

## Run with Docker Compose through WSL

Build the image and start the API:

```powershell
wsl docker compose up --build --detach
```

Verify it from PowerShell:

```powershell
Invoke-WebRequest http://localhost:8080/health
```

Inspect the running service and logs:

```powershell
wsl docker compose ps
wsl docker compose logs --follow api
```

Stop the application and remove its container and network:

```powershell
wsl docker compose down
```

After the image has been built, start it again without rebuilding:

```powershell
wsl docker compose up --detach
```

## Continuous integration

The workflow in `.github/workflows/ci.yml` runs when:

- A commit is pushed to `main`.
- A pull request targets `main`.

The pipeline performs these stages:

```text
Checkout -> Install .NET 10 -> Restore -> Release build -> Tests and coverage -> Upload results
                                                                    |
                                                                    v
                                              Build container -> Run -> Probe /health
                                                                    |
                                                       main push only
                                                                    v
                                                            Publish to GHCR
                                                                    |
                                                                    v
                                              Deploy staging -> Verify SHA -> Probe /health
```

Test results and coverage are uploaded as the `test-results` workflow artifact and retained for seven days. The workflow has read-only repository permissions, a ten-minute job timeout, and cancels an obsolete run when a newer commit is pushed for the same branch or pull request.

For a pull request, CI builds and smoke-tests the image without publishing it. After a merge pushes a commit to `main`, the exact smoke-tested image is published to GitHub Container Registry with immutable commit-SHA and convenience `latest` tags:

```text
ghcr.io/tanmaysm/cicdtraining-api:<commit-sha>
ghcr.io/tanmaysm/cicdtraining-api:latest
```

Only the main-only publishing job receives `packages: write` permission. It authenticates with the short-lived repository `GITHUB_TOKEN`; no personal access token or registry password is required.

After publishing, the release job triggers the Render deploy hook with the immutable commit-SHA image tag. It waits until staging's `/version` endpoint reports that exact SHA before checking `/health`. The Render deploy hook and public service URL are stored as the `RENDER_DEPLOY_HOOK_URL` and `RENDER_SERVICE_URL` repository secrets.

## Development workflow

The `main` branch is protected. Changes should be made through a feature branch and pull request:

```powershell
git switch main
git pull
git switch -c feature/short-description

# Make and verify the change.
dotnet test CICDTraining.slnx --configuration Release

git add .
git commit -m "Describe the change"
git push -u origin feature/short-description
```

Open a pull request with `main` as the base branch. The required `Build and test` check must pass before merging. Direct updates, force pushes, and deletion of `main` are blocked by the repository ruleset.

After merging:

```powershell
git switch main
git pull
git branch -d feature/short-description
```

## Roll back staging

Every successful main build publishes an immutable commit-SHA image. To restore an earlier version:

1. Open the repository's **Actions** page.
2. Select **Roll back staging**.
3. Select **Run workflow**.
4. Enter the full 40-character SHA tag of a previously published image.
5. Run the workflow from the default branch.

The workflow validates the tag, asks Render to deploy that image, waits until `/version` reports the requested SHA, and then checks `/health`. A rollback does not rebuild the application and does not change Git history. A later successful main deployment will move staging forward again.

## CI/CD training progress

- [x] Create the API and test projects
- [x] Apply dependency inversion with `ITaskStore`
- [x] Add model validation and duplicate-ID behavior
- [x] Add unit and HTTP integration tests
- [x] Create the GitHub Actions CI pipeline
- [x] Protect `main` with a required CI check
- [x] Build and run a multi-stage, non-root container
- [x] Add Docker Compose for repeatable local execution
- [x] Build and smoke-test the container image in GitHub Actions
- [x] Publish the verified image to GitHub Container Registry after merge
- [x] Deploy automatically to a free Render staging service
- [x] Verify the deployed SHA and smoke-test staging health
- [x] Add a manually triggered, verified staging rollback workflow
- [ ] Practice rolling back and then rolling forward to the latest image
