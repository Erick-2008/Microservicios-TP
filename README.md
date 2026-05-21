# Microservicios---TP

## Descripción del Proyecto

Implementación de una arquitectura de **Microservicios**. El sistema simula un proceso de compra distribuido con control de stock y saldo de usuarios.

### Requisitos Implementados

### 1. ServicioUsuarios (Puerto 5001)
- Endpoint original: `GET /api/usuarios/{id}/saldo`
- **Nuevo endpoint**: `POST /api/usuarios/{id}/debitar`
  - Recibe un objeto con el `Monto` a debitar.
  - Verifica si el usuario tiene saldo suficiente.
  - Si tiene saldo → debita y retorna `OK`.
  - Si no tiene → retorna `BadRequest`.

### 2. ServicioCatálogo (Puerto 5002)
- Endpoint original mejorado: `GET /api/productos/{id}`
  - Ahora devuelve también el **Stock** disponible.
- **Nuevo endpoint**: `POST /api/productos/{id}/descontar`
  - Resta 1 unidad del stock del producto.
  - Si no hay stock → retorna `BadRequest("No hay stock")`.

### 3. ServicioPedidos - Orquestador (Puerto 5003)
**Flujo completo de checkout:**
1. Consulta el producto y su stock en el Catálogo.
2. Reserva el producto (`POST /descontar`).
3. Cobra el monto al usuario (`POST /debitar`).

**Manejo de errores:**
- Si falla la reserva de stock → se detiene.
- Si falla el débito después de reservar stock → retorna **HTTP 500** indicando estado inconsistente.

### 4. ApiGateway (Puerto 5000)
- Actúa como punto único de entrada.
- **Endpoints públicos:**
  - `GET /catalogo/{id}` → Proxy al ServicioCatálogo
  - `GET /usuarios/{id}` → Proxy al ServicioUsuarios
  - `POST /checkout` → Reenvía la compra al ServicioPedidos

---

## Resultado Esperado

El sistema debe permitir realizar una compra completa de forma distribuida y segura:

1. El cliente llama al **ApiGateway** (`POST /checkout`).
2. El Gateway reenvía la petición al ServicioPedidos.
3. El orquestador coordina:
   - Verifica stock
   - Reserva el producto
   - Cobra al usuario
4. Devuelve confirmación de compra o error correspondiente.

**Comportamiento esperado:**
- Compra exitosa → Stock y saldo se actualizan correctamente.
- Saldo insuficiente → Compra rechazada (no se afecta stock).
- Stock insuficiente → Compra rechazada.
- Error después de reservar stock → Error 500 "Estado inconsistente".

---

## Puertos

- `/ApiGateway` → Puerto 5000
- `/ServicioUsuarios` → Puerto 5001
- `/ServicioCatalogo` → Puerto 5002
- `/ServicioPedidos` → Puerto 5003