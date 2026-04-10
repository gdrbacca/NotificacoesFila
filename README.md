## My Second Contact with .NET  😄

<br/>

<p>Its another simple project made in <strong>.NET 8</strong>, using EntityFramework and SQLServer, also RabbitMQ and MailKit. <br/>Consists in 1 web API (NotificacoesFila) and 1 Service Worker (Notificacoes.Worker), where the only goal is to register a user and receive an email.</p>
<p>The goal of this project is to practice messaging and sending simple emails.</p>

<div display="flex" align="center">
    <img heigth="50" width="50" src="https://raw.githubusercontent.com/marwin1991/profile-technology-icons/refs/heads/main/icons/_net_core.png"></img>    
    <img heigth="50" width="50" src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/entityframeworkcore/entityframeworkcore-original.svg" />
    <img heigth="50" width="50" src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/microsoftsqlserver/microsoftsqlserver-plain.svg" />
    <img heigth="50" width="50" src="https://cdn.jsdelivr.net/gh/devicons/devicon@latest/icons/rabbitmq/rabbitmq-original.svg" />
</div>


### Getting started

<p>Inside the folders <u>\docker-rabbitmq</u> and <u>\docker-sqlserver</u> you can find the docker-compose.yaml files. To run each of them:</p>

```bash
docker compose up -D
```

<i>*use a good password</i>

<p>Then you can run the API project and the worker project. You can use VS Code or Visual Studio to see the code better and compile. The swagger shows you the endpoints in browser very well to test.</p>

</br>

### Endpoints

<strong>Usuario:</strong>

| Method |  Endpoint  |
|:-----|:--------:|
| GET   | `/api/Usuario` |
| POST   |  `/api/Usuario/{id}`  |
