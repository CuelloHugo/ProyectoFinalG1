# API DE PERFILES DE USUARIO

## Resumen de Endpoints

Esta documentación describe los endpoints para gestionar perfiles de usuario en el sistema de préstamos.

---

## ?? Autenticación

Todos los endpoints (excepto login y registro) requieren un token JWT válido en el header:
```
Authorization: Bearer {token}
```

---

## ?? ENDPOINTS DE PERFIL

### 1. Obtener Mi Perfil
**GET** `/api/profile/me`

Obtiene el perfil completo del usuario autenticado. **USAR ESTE ENDPOINT AL INICIAR SESIÓN Y AL REFRESCAR LA PÁGINA.**

**Headers:**
```
Authorization: Bearer {token}
```

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "userName": "usuario@ejemplo.com",
    "nombre": "Juan",
    "apellido": "Pérez",
    "nombreCompleto": "Juan Pérez",
    "direccion": "Calle Principal #123",
    "telefono": "809-555-1234",
    "cedula": "001-1234567-8",
    "referencia": "María García",
    "telefonoReferencia": "809-555-5678",
    "fotoUrl": "http://localhost:5000/Uploads/FotosPerfil/user_1_20260117120000.jpg",
    "estado": "Activo",
    "fechaRegistro": "2026-01-01T00:00:00Z",
    "fechaActualizacion": "2026-01-17T12:00:00Z",
    "roles": ["Cliente"],
    "rolPrincipal": "Cliente",
    "carteraVirtualId": 1,
    "saldoCartera": 5000.00
  }
}
```

---

### 2. Actualizar Perfil (JSON)
**PUT** `/api/profile/update`

Actualiza los datos del perfil sin foto.

**Headers:**
```
Authorization: Bearer {token}
Content-Type: application/json
```

**Body:**
```json
{
  "nombre": "Juan Carlos",
  "apellido": "Pérez López",
  "direccion": "Av. Nueva #456",
  "telefono": "809-555-9999",
  "cedula": "001-1234567-8",
  "referencia": "Pedro Martínez",
  "telefonoReferencia": "809-555-1111"
}
```

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "message": "Perfil actualizado correctamente.",
  "user": { /* objeto usuario completo */ }
}
```

---

### 3. Subir Foto de Perfil
**POST** `/api/profile/upload-photo`

Sube o actualiza la foto de perfil. **LA FOTO ANTERIOR SE ELIMINA AUTOMÁTICAMENTE.**

**Headers:**
```
Authorization: Bearer {token}
Content-Type: multipart/form-data
```

**Body (FormData):**
- `foto` o `photo` o `image` o `file`: Archivo de imagen (JPG, PNG, GIF, WEBP)

**Restricciones:**
- Tamaño máximo: **5MB**
- Formatos permitidos: `.jpg`, `.jpeg`, `.png`, `.gif`, `.webp`

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "message": "Foto de perfil actualizada correctamente",
  "fotoUrl": "http://localhost:5000/Uploads/FotosPerfil/user_1_20260117120000.jpg",
  "user": { /* objeto usuario completo */ }
}
```

---

### 4. Actualizar Perfil con Foto
**POST** `/api/profile/update-with-photo`

Actualiza todos los datos del perfil incluyendo foto en una sola solicitud.

**Headers:**
```
Authorization: Bearer {token}
Content-Type: multipart/form-data
```

**Body (FormData):**
- `nombre`: string
- `apellido`: string
- `direccion`: string
- `telefono`: string
- `cedula`: string
- `referencia`: string
- `telefonoReferencia`: string
- `foto`: Archivo de imagen (opcional, máximo 5MB)

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "message": "Perfil actualizado correctamente",
  "user": { /* objeto usuario completo */ }
}
```

---

### 5. Eliminar Foto de Perfil
**DELETE** `/api/profile/photo`

Elimina la foto de perfil actual.

**Headers:**
```
Authorization: Bearer {token}
```

**Respuesta exitosa (200):**
```json
{
  "success": true,
  "message": "Foto de perfil eliminada",
  "user": { /* objeto usuario completo */ }
}
```

---

## ?? IMPORTANTE PARA EL FRONTEND

### Flujo Correcto de Gestión de Perfil

1. **Al iniciar sesión:**
```javascript
// 1. Hacer login
const loginResponse = await fetch('/api/auth/login', {
  method: 'POST',
  headers: { 'Content-Type': 'application/json' },
  body: JSON.stringify({ email, password })
});
const { token, user } = await loginResponse.json();

// 2. Guardar token (SOLO el token, no los datos del usuario)
localStorage.setItem('token', token);

// 3. Usar los datos del usuario de la respuesta del login
// NO guardar en localStorage - usar estado de React/Vue/Angular
setUser(user);
```

2. **Al cargar la aplicación (si hay token guardado):**
```javascript
const token = localStorage.getItem('token');
if (token) {
  // SIEMPRE obtener datos frescos del backend
  const response = await fetch('/api/profile/me', {
    headers: { 'Authorization': `Bearer ${token}` }
  });
  const { user } = await response.json();
  setUser(user); // Actualizar estado con datos del backend
}
```

3. **Al subir foto de perfil:**
```javascript
const uploadPhoto = async (file) => {
  const formData = new FormData();
  formData.append('foto', file); // El campo debe llamarse 'foto'

  const response = await fetch('/api/profile/upload-photo', {
    method: 'POST',
    headers: { 'Authorization': `Bearer ${token}` },
    body: formData // NO incluir Content-Type, el navegador lo pone automáticamente
  });
  
  const { success, user, fotoUrl } = await response.json();
  
  if (success) {
    // Actualizar estado con el usuario devuelto por el backend
    setUser(user);
    // La URL de la foto está en user.fotoUrl
  }
};
```

4. **Al actualizar perfil completo con foto:**
```javascript
const updateProfileWithPhoto = async (datos, fotoFile) => {
  const formData = new FormData();
  formData.append('nombre', datos.nombre);
  formData.append('apellido', datos.apellido);
  formData.append('telefono', datos.telefono);
  formData.append('direccion', datos.direccion);
  formData.append('cedula', datos.cedula);
  
  if (fotoFile) {
    formData.append('foto', fotoFile);
  }

  const response = await fetch('/api/profile/update-with-photo', {
    method: 'POST',
    headers: { 'Authorization': `Bearer ${token}` },
    body: formData
  });
  
  const { success, user } = await response.json();
  
  if (success) {
    setUser(user); // Actualizar estado con datos del backend
  }
};
```

### ? LO QUE NO DEBE HACER EL FRONTEND

1. **NO guardar la foto en localStorage como base64**
   ```javascript
   // ? INCORRECTO
   localStorage.setItem('userPhoto', base64Image);
   ```

2. **NO usar datos estáticos o mock para la foto**
   ```javascript
   // ? INCORRECTO
   const defaultPhoto = '/static/default-avatar.png';
   ```

3. **NO confiar en localStorage para los datos del usuario**
   ```javascript
   // ? INCORRECTO
   const user = JSON.parse(localStorage.getItem('user'));
   ```

4. **NO mostrar "guardado localmente" - siempre debe guardarse en el servidor**

### ? LO QUE DEBE HACER EL FRONTEND

1. **Guardar SOLO el token en localStorage**
2. **Siempre obtener datos del backend con `/api/profile/me`**
3. **Subir fotos al servidor con `/api/profile/upload-photo`**
4. **Usar la URL devuelta por el backend para mostrar la imagen**
5. **Manejar fallback cuando `fotoUrl` es null:**
   ```javascript
   <img 
     src={user.fotoUrl || '/default-avatar.png'} 
alt={user.nombreCompleto}
     onError={(e) => { e.target.src = '/default-avatar.png'; }}
   />
   ```

---

## ?? ENDPOINTS DE USUARIOS (Admin)

### 6. Listar Usuarios
**GET** `/api/users`

Lista todos los usuarios. Solo SuperAdmin y Analista.

**Query params (opcional):**
- `role`: Filtrar por rol ("Cliente", "Analista", "SuperAdmin")

---

### 7. Obtener Usuario por ID
**GET** `/api/users/{userId}`

Obtiene un usuario específico. Solo SuperAdmin y Analista.

---

### 8. Cambiar Estado de Usuario
**PUT** `/api/users/{userId}/estado`

Cambia el estado de un usuario. Solo SuperAdmin.

**Body:**
```json
{
  "estado": "Activo" | "Inactivo" | "Suspendido"
}
```

---

## ?? AUTENTICACIÓN

### Login
**POST** `/api/auth/login`

**Body:**
```json
{
  "email": "usuario@ejemplo.com",
  "password": "contraseña123"
}
```

**Respuesta exitosa (200):**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "user": {
    "id": 1,
    "email": "usuario@ejemplo.com",
    "nombre": "Juan",
    "apellido": "Pérez",
    "nombreCompleto": "Juan Pérez",
 "fotoUrl": "http://localhost:5000/Uploads/FotosPerfil/user_1.jpg",
    "estado": "Activo",
    "fechaRegistro": "2026-01-01T00:00:00Z",
    "fechaActualizacion": "2026-01-17T12:00:00Z",
    "roles": ["Cliente"],
    "rolPrincipal": "Cliente",
    "carteraVirtualId": 1,
    "saldoCartera": 5000.00
  }
}
```

---

## ?? NOTAS IMPORTANTES

### Persistencia de Datos
- ? Todos los datos se guardan en la base de datos del backend
- ? La foto de perfil se guarda en `/wwwroot/Uploads/FotosPerfil/`
- ? La URL de la foto se almacena en el campo `FotoUrl` del usuario
- ? Al iniciar sesión, el perfil completo se devuelve con la foto
- ? Cada usuario tiene su propia foto, identificada por `user_{userId}_...`

### Validaciones del Backend
- ? Email único
- ? **Tamaño máximo de imagen: 5MB**
- ? Formatos de imagen: JPG, PNG, GIF, WEBP
- ? Estados válidos: Activo, Inactivo, Suspendido
- ? Usuarios inactivos/suspendidos no pueden iniciar sesión
- ? Fotos anteriores se eliminan automáticamente al subir una nueva
