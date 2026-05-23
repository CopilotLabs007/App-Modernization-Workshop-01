# 🎬 GitHub Copilot App Modernization – Workshop Demo Scenarios

> 📖 **Reference:** [GitHub Copilot Modernization Documentation](https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/)

---

## 📋 Prerequisites (All Scenarios)

| ⚙️ Requirement | 📝 Details |
|-------------|--------|
| 💻 VS Code | Latest version with GitHub Copilot enabled |
| 🖥️ Visual Studio | 17.14+ (for .NET scenarios) |
| 🧩 Extensions | See [installed extensions](images/extensions-marketplace-modernization.png) |
| 🤖 GitHub Copilot | Active subscription with Agent Mode access |
| ☕ Java | JDK 8, 11, 17, 21 installed (for Java scenarios) |
| 🟣 .NET | .NET 8.0 / 9.0 SDK (for .NET scenarios) |
| 📦 Maven | 3.8+ (for Java scenarios) |

---

## ☕ Scenario 1: Java Upgrade (Java 8 → Java 21 + Spring Boot 3.x)

🔌 **Extension:** GitHub Copilot modernization – upgrade for Java

### 📝 Steps
1. 📂 Open `java-8-bootcamp` folder in VS Code
2. 🔨 Build baseline: `mvn clean install -U` (expect test failures on Java 8)
3. 🔌 Click the **Java Upgrade** extension icon in the sidebar
4. ▶️ Click **Upgrade Java Project** → follow prompts
5. 🤖 Alternatively, open Copilot Agent Mode and prompt:
   ```
   Upgrade this Java application to Java 21 and Spring Boot 3.5 using java upgrade tools
   ```
6. 👀 Review the generated upgrade plan
7. ✅ Accept changes → rebuild with Java 21
8. 🎉 Verify: `mvn clean install` passes, app runs on `http://localhost:8080`

### 🌟 What to Highlight
- 📜 Automatic `pom.xml` dependency updates
- 🔁 API replacements (e.g., `javax.*` → `jakarta.*`)
- ⚙️ Spring Boot configuration migration
- ✅ Build validation and test fixes

---

## 🟣 Scenario 2: .NET Upgrade (.NET Framework 4.8 → .NET 8)

🔌 **Extension:** GitHub Copilot modernization for .NET

### 📝 Steps
1. 📂 Open `dotnet-mvc/MVC5_Testing_1.sln` in Visual Studio
2. 🔨 Build the solution to confirm baseline compiles
3. 🔧 Right-click Solution → **Upgrade with GitHub Copilot**
4. 🎯 Select target framework: **.NET 8.0**
5. 👀 Review the upgrade plan (SDK-style conversion, package replacements)
6. ▶️ Accept and let the agent execute
7. 🤖 Resolve any remaining build issues with Copilot assistance
8. 🎉 Run the upgraded application and tests

### 🌟 What to Highlight
- 📄 csproj conversion (non-SDK → SDK-style)
- 🔄 `Global.asax` → `Program.cs` minimal hosting
- 📦 Unity DI → built-in DI container
- 📦 NuGet package modernization
- 🛡️ Security vulnerability remediation

---

## 🔍 Scenario 3: Assessment & Migration Planning

🔌 **Extension:** GitHub Copilot modernization (Upgrade and migrate your applications to Azure)

### 📝 Steps
1. 💻 Open project in VS Code with Agent Mode
2. 🤖 Prompt:
   ```
   @modernize-azure-java Assess this Java application for Azure migration
   ```
3. 📊 Review the assessment report: dependencies, issues, migration effort
4. 💬 Prompt to generate a migration plan:
   ```
   @modernize-azure-java Create a migration plan for this application
   ```
5. 📋 Review predefined tasks (secret management, messaging, identity)

### 🌟 What to Highlight
- 🤖 Automated codebase analysis
- 🔗 Dependency mapping and risk identification
- 💡 Actionable remediation strategies
- ☁️ Predefined migration tasks for common Azure services

---

## 📦 Scenario 4: Containerization & Deployment to Azure

### 📝 Steps
1. ✅ After upgrade is complete (Scenario 1 or 2), prompt:
   ```
   @modernize-azure-java Containerize this application and prepare for Azure deployment
   ```
2. 🐳 Review generated Dockerfile
3. 📜 Review Infrastructure-as-Code (Bicep/ARM templates)
4. 🔄 Review CI/CD pipeline configuration
5. ☁️ Deploy to Azure Container Apps or App Service

### 🌟 What to Highlight
- 🐳 Dockerfile generation
- 📜 IaC file creation for Azure
- 🔄 CI/CD pipeline setup
- 🏁 End-to-end modernization workflow

---

## 🛡️ Scenario 5: CVE / Security Vulnerability Fix

### 📝 Steps
1. 🔍 After upgrade, prompt in Agent Mode:
   ```
   Scan this project for CVE vulnerabilities and fix them
   ```
2. ⚠️ Review identified vulnerabilities
3. ✅ Accept automated fixes (dependency version bumps, code changes)
4. 🔨 Rebuild and verify

### 🌟 What to Highlight
- 🔒 Integrated security scanning post-upgrade
- 🤖 Automated CVE remediation
- 📋 Maintained compliance throughout modernization

---

## ⌨️ Scenario 6: Modernization Agent CLI (Preview)

> 🏗️ For architects managing multiple applications at scale.

### 📝 Steps
1. 📥 Install the Modernization CLI
2. 🔍 Run batch assessment across repos:
   ```bash
   modernize assess --batch --config repos.yaml
   ```
3. 📋 Generate upgrade plans for multiple projects
4. 🤝 Hand off plans to developers for IDE-based execution

### 🌟 What to Highlight
- 📊 Portfolio-level assessment
- ⚡ Batch upgrade orchestration
- 🏗️ Architect → Developer handoff workflow
- 🔄 CI/CD integration for automated upgrades

---

## 🎯 Key Capabilities Summary

| 📌 Capability | 📝 Description |
|------------|-------------|
| 🔍 **Assessment & Planning** | Analyze code, config, dependencies; generate modernization plans |
| 🔧 **Code Transformations** | Upgrade runtime/framework, replace APIs, update dependencies |
| 🛡️ **Modernize & Secure** | Build validation, test migration, CVE scanning & fixes |
| 🚢 **Containerize & Deploy** | Dockerfile, IaC, CI/CD pipeline generation |

---

## 🌐 Supported Languages & Frameworks

| 💻 Language | ⬆️ Upgrade Scenarios | ☁️ Migration to Azure |
|----------|------------------|-----------------|
| ☕ **Java** | Java 8/11/17 → 21, Spring Boot 2.x → 3.x | App Service, Container Apps, AKS |
| 🟣 **.NET** | .NET Framework 4.x → .NET 8/9 | App Service, Container Apps, AKS |

---

## 🔗 Useful Links

- 🏠 [Overview](https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/overview)
- ☕ [Java Upgrade Quickstart](https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/quickstart-upgrade)
- 🟣 [.NET Upgrade Guide](https://learn.microsoft.com/en-us/dotnet/core/porting/github-copilot-app-modernization/how-to-upgrade-with-github-copilot)
- ⌨️ [Modernization Agent CLI](https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/modernization-agent/overview)
- 🌐 [Languages Supported](https://learn.microsoft.com/en-us/azure/developer/github-copilot-app-modernization/languages)
