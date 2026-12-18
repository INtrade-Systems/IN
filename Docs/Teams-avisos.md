# Avisos por Microsoft Teams: cómo conectarlo (una sola vez)

Cuando se publica un aviso, la app lo manda por correo a todos y además se lo pasa a un **flujo de trabajo de Teams**. Ese flujo le escribe por **chat personal** a cada persona, a través del bot "Flujos de trabajo". Solo hay que crear el flujo una vez y pegar su enlace en la app.

## 1. Crear el flujo en Teams

1. En Teams abre **Aplicaciones → Flujos de trabajo (Workflows)** → **Nuevo flujo → Crear desde cero**.
2. **Desencadenador:** busca *"Cuando se recibe una solicitud de webhook de Teams"* (*When a Teams webhook request is received*). En **Quién puede desencadenar el flujo**, elige **Cualquiera**.
3. **Nuevo paso → "Aplicar a cada uno"** (*Apply to each*). En el campo de la lista, pega esta expresión:
   `triggerBody()?['destinatarios']`
4. Dentro de "Aplicar a cada uno", agrega **"Publicar tarjeta en un chat o canal"** (*Post card in a chat or channel*) y llénalo así:
   - **Publicar como:** Bot de flujo (*Flow bot*)
   - **Publicar en:** Chat con el bot de flujo (*Chat with Flow bot*)
   - **Destinatario:** en expresión, `items('Aplicar_a_cada_uno')?['correo']`. Si el paso quedó en inglés, usa `items('Apply_to_each')?['correo']`.
   - **Tarjeta adaptable:** en expresión, `triggerBody()?['tarjeta']`
5. **Guarda** el flujo. Abre otra vez el desencadenador y **copia la URL** que aparece (empieza con `https://…`).

## 2. Pegar el enlace en la app

La URL funciona como contraseña: no la escribas en `appsettings.json`. En la carpeta del proyecto ejecuta este comando, cambiando la parte entre comillas por la URL que copiaste:

```powershell
dotnet user-secrets set "Teams:WebhookAvisos" "PEGA-AQUÍ-LA-URL"
```

En el servidor, usa en su lugar la variable de entorno `Teams__WebhookAvisos`. Después reinicia la app.

## 3. Probar

Publica un aviso. Debe salir el mensaje "Se está enviando por correo y por Teams…", y a cada persona le llegan:
- un correo de "Intradesystem RH";
- un chat del bot "Flujos de trabajo" en Teams, con el aviso y el botón **Abrir el portal de RH**.

Si algo no llega, el aviso queda publicado igual y el motivo se guarda en `App_Data/logs/errores-AAAAMMDD.log` (AAAAMMDD es la fecha). Además, en Teams → Flujos de trabajo → tu flujo → **Historial de ejecuciones** se ve si el flujo falló.
