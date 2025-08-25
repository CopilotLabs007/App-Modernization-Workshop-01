# Step 1: Set up your development environment
1. GitHub Copilot app modernization - upgrade for Java
2. Install Java 8 or later
3. Set up your IDE (e.g., IntelliJ IDEA, Eclipse)
4. Clone the repository
5. Import the project into your IDE
6. Build the project using Maven or Gradle
`cd java-8-bootcamp && mvn clean install -U`
7. Ignore test failures
8. Run the application
`mvn spring-boot:run -Dmaven.test.skip=true`
9. Access the application at `http://localhost:8080`

# Step 2: Upgrade Steps