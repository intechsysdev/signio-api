Signio invita a los clientes nuevos a **vincularse en línea** y sigue cada invitación: si se envió, si llegó y si la persona la abrió. Las envía por **SMS** (Infobip) o por **WhatsApp** (Gupshup).

## Cómo leer esta página

- El menú de la izquierda agrupa los módulos por tema. Cada endpoint explica qué hace, qué recibe y qué devuelve.
- Con **Ctrl + K** se busca por nombre, por ejemplo `plantilla`.
- El botón **Probar** de cada endpoint envía una llamada **real a este servidor**. Los de envío mandan mensajes de verdad, y pueden tener costo.

La etiqueta `Sin credenciales` marca los que no piden usuario ni clave. Son los que llaman Infobip y Gupshup.

## Primera llamada

1. **Pida las credenciales** de Signio a Intechsys. Son un usuario y una clave del API.
2. **Escríbalas** en el cuadro de autenticación de esta página.
3. **Pruebe** `GET /api/v1/whatsapp/templates`, que no recibe parámetros. Si responde una lista, ya está conectado.

```bash
curl -u "USUARIO:CLAVE" "https://SERVIDOR/api/v1/whatsapp/templates"
```

```javascript
const respuesta = await fetch("https://SERVIDOR/api/v1/whatsapp/templates", {
  headers: { Authorization: "Basic " + btoa("USUARIO:CLAVE") },
});
const plantillas = await respuesta.json();
```

## Conceptos que se repiten

| Nombre | Qué es |
| --- | --- |
| `tenant` | Código de la compañía, en mayúsculas: `RE` Recamier, `DD` Dermodis, `LA` Lansey, `KR` Keramer. |
| `messageId` | Identificador del mensaje enviado. Une el envío con los avisos de entrega. |
| Plantilla | Mensaje de WhatsApp aprobado con anticipación. Es obligatoria para escribirle primero a alguien. |
| `templateName` | Nombre de la plantilla en Signio, por ejemplo `onboarding_inicio`. |
| `templateId` | Identificador de la plantilla en Gupshup. |
| Aceptación (`optin`) | Autorización de la persona para recibir mensajes de WhatsApp. |

### Estados de un cliente

| Estado | Qué significa |
| --- | --- |
| *(vacío)* | Pendiente: todavía no se le envía la invitación. |
| `P` | Enviado, sin confirmar la entrega. |
| `E` | Entregado. |
| `O` | Abierto. |

## Formatos

- **Celulares:** con indicativo del país y sin signos, por ejemplo `573001234567`.
- **Nombres de los campos:** las respuestas empiezan en minúscula (`messageId`).
- **Compañía:** use uno de los códigos de la tabla. Con un código desconocido, la consulta de clientes usa la base por defecto.

## Cómo interpretar la respuesta

| Código | Qué pasó | Qué hacer |
| --- | --- | --- |
| `200` | La llamada se procesó. | En los envíos masivos, revise `success` en cada resultado. |
| `204` | No hay dato que devolver. | La compañía no está configurada. |
| `400` | Falta un dato o Gupshup rechazó el envío. | Lea el motivo en `errorMessage`. |
| `401` | Faltan las credenciales o están mal. | Revise usuario y clave del API. |
| `404` | La plantilla no existe. | Revise la compañía y el nombre. |
| `500` | Error interno. | Repórtelo con la hora y la dirección que llamó. |

## Recorridos frecuentes

### Invitar a un cliente

1. `Creacion/GetListConfig/{tenant}`: saber por qué canal envía la compañía.
2. `Creacion/GetList/{tenant}`: traer los clientes pendientes.
3. `whatsapp/send/template`: enviar la invitación con `compania` y `codigoCliente`, para que Signio guarde el envío.
4. Si fue por SMS, guardar el envío con `Creacion/UpdateState`.
5. Los avisos de Gupshup o Infobip actualizan el estado solos.

### Agregar una plantilla nueva

1. Crearla en Gupshup y esperar su aprobación.
2. `whatsapp/templates/remote/{tenant}`: copiar su identificador.
3. `POST whatsapp/templates`: registrarla en Signio con ese `templateId`, sus `paramNames` en orden y `enabled` en `true`.
4. Probarla con `whatsapp/send/template` a un número propio.

### Un mensaje no sale

1. `whatsapp/config/{tenant}`: revisar que esté habilitado y tenga número y llave.
2. `whatsapp/templates/{tenant}/{name}`: revisar que la plantilla tenga `templateId` y esté habilitada.
3. Leer `errorMessage` y `rawResponse` en la respuesta del envío.
