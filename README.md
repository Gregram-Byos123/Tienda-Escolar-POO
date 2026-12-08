# Tienda Escolar: Clases, Objetos y Encapsulamiento

**Asignatura:** Desarrollo de Aplicaciones y Sistemas de Información
**Profesor:** Gamalier Reyes
**Estudiante:**
- Gregory Emanuel Zorrilla Ramos (No. de lista 19)

## Descripción

La tienda escolar anotaba sus productos en un cuaderno y aparecieron precios en negativo y ventas de artículos agotados. Este programa en C# define la clase `Producto` con sus atributos privados y reglas de validación para impedir esos errores.

## Estructura del proyecto

| Archivo | Contenido |
|---|---|
| `Producto.cs` | Clase `Producto` (atributos privados, constructor, propiedades, `Vender`, `Reabastecer`, `MostrarInformacion`) |
| `Program.cs` | Programa interactivo: el usuario registra los productos y opera con un menú |
| `capturas/` | Capturas de la ejecución |

## Reglas implementadas

| Regla | Cómo se cumple |
|---|---|
| Atributos privados | `_codigo`, `_nombre`, `_precio`, `_existencia` son `private` |
| El código no se modifica | El `set` de `Codigo` lanza error si el código ya fue asignado |
| El nombre no puede quedar vacío | El `set` de `Nombre` lanza error si está vacío o solo tiene espacios |
| El precio debe ser mayor que cero | El `set` de `Precio` rechaza valores menores o iguales a 0 |
| La existencia no puede ser negativa | El `set` de `Existencia` rechaza valores menores que 0 |
| Constructor con datos válidos | Usa las propiedades, por lo que reutiliza las mismas validaciones |
| `Vender(cantidad)` | Rechaza cantidad <= 0 y cantidad mayor que la existencia |
| `Reabastecer(cantidad)` | Rechaza cantidad <= 0 |
| `MostrarInformacion()` | Imprime código, nombre, precio y existencia |

## Cómo ejecutarlo (Visual Studio Community)

1. Abrir Visual Studio Community y elegir **Crear un proyecto nuevo**.
2. Seleccionar la plantilla **Aplicación de consola** (C#), ponerle el nombre `TiendaEscolar` y crear el proyecto.
3. Reemplazar el contenido de `Program.cs` por el de este repositorio.
4. Agregar la clase: clic derecho en el proyecto, **Agregar > Clase**, nombrarla `Producto.cs` y pegar el contenido del archivo de este repositorio.
5. Ejecutar con **Ctrl + F5** (Iniciar sin depurar) para que la consola quede abierta y se pueda tomar la captura.

## Uso del programa

El programa es interactivo: el usuario escribe todos los datos por consola.

1. Al iniciar, pide registrar **tres productos** (código, nombre, precio y existencia). Si algún dato es inválido, el producto se rechaza con el motivo y se vuelve a pedir.
2. Luego muestra un menú con todas las operaciones de la actividad:

| Opción | Qué hace | Qué usa de la clase |
|---|---|---|
| 1 | Registrar otro producto | Constructor |
| 2 | Mostrar información de los productos | `MostrarInformacion()` |
| 3 | Vender | `Vender(cantidad)` |
| 4 | Reabastecer | `Reabastecer(cantidad)` |
| 5 | Modificar nombre | Propiedad `Nombre` |
| 6 | Modificar precio | Propiedad `Precio` |
| 7 | Modificar existencia | Propiedad `Existencia` |
| 8 | Modificar código | Propiedad `Codigo` (siempre rechaza el cambio) |
| 9 | Salir | |

### Cómo probar los casos inválidos

| Caso | Qué escribir | Resultado esperado |
|---|---|---|
| Precio negativo | Registrar un producto con precio `-45` (o usar la opción 6) | `RECHAZADO -> El precio debe ser mayor que cero.` |
| Nombre vacío | Registrar un producto dejando el nombre en blanco, o usar la opción 5 con Enter | `RECHAZADO -> El nombre no puede quedar vacío.` |
| Venta mayor que la existencia | Opción 3, elegir un producto con 5 en existencia y vender `40` | `RECHAZADO -> No hay suficiente existencia. Disponible: 5, solicitado: 40.` |

Otras reglas que también se pueden comprobar:

| Regla | Cómo probarla | Resultado esperado |
|---|---|---|
| El código no se modifica | Opción 8 con cualquier código nuevo | `RECHAZADO -> El código no puede modificarse después de creado.` |
| La existencia no es negativa | Opción 7 con `-3` | `RECHAZADO -> La existencia no puede ser negativa.` |
| Cantidades mayores que cero | Opción 3 o 4 con `0` | `RECHAZADO -> La cantidad a vender debe ser mayor que cero.` (o `a reabastecer`) |

### Ejemplo de ejecución

```
=== TIENDA ESCOLAR ===
Registre al menos tres productos para comenzar.

--- Producto 1 de 3 ---
Código: P001
Nombre: Cuaderno rayado
Precio: -45
Existencia: 30
RECHAZADO -> El precio debe ser mayor que cero.
Intente de nuevo.

--- Producto 1 de 3 ---
Código: P001
Nombre: Cuaderno rayado
Precio: 45
Existencia: 30
Producto registrado correctamente.
```

## Capturas de las pruebas

Agregué en la carpeta `capturas/` las imágenes de la ejecución y las enlacé aquí:

<img width="1917" height="972" alt="Screenshot 2026-12-07 223353" src="https://github.com/user-attachments/assets/2f2cf1cc-6d34-4344-8a15-180c385c6608" />
<img width="1917" height="400" alt="Screenshot 2026-12-07 223102" src="https://github.com/user-attachments/assets/77f49fac-18f9-42f7-8f67-5e6a32b3d104" />
<img width="1917" height="860" alt="Screenshot 2026-12-07 222933" src="https://github.com/user-attachments/assets/6502e9dc-64c1-47ba-b615-42e40f2c801a" />
<img width="1917" height="915" alt="Screenshot 2026-12-07 222605" src="https://github.com/user-attachments/assets/f4292509-2eb1-48d7-8ecf-25fe168847c5" />
<img width="1917" height="782" alt="Screenshot 2026-12-07 222515" src="https://github.com/user-attachments/assets/97298c1a-956b-4983-801c-aed347a951e2" />
<img width="1917" height="995" alt="Screenshot 2026-12-07 222253" src="https://github.com/user-attachments/assets/eeed4e92-a8b3-4d2e-9832-e84b68df7d91" />
<img width="1917" height="997" alt="Screenshot 2026-12-07 221638" src="https://github.com/user-attachments/assets/c3562468-7528-431c-8cde-759caedd40ac" />
<img width="1920" height="1080" alt="Screenshot 2026-12-07 214837" src="https://github.com/user-attachments/assets/7895c765-ac74-4198-8630-2fd8ad2b22a7" />
<img width="1307" height="151" alt="Screenshot 2026-12-07 223810" src="https://github.com/user-attachments/assets/5cf9f66e-46dd-42fc-90d6-083eef6a5851" />


## Preguntas de reflexión

**1. ¿Qué diferencia hay entre la clase Producto y los objetos que creaste?**
La clase `Producto` es el molde: define qué datos tiene un producto y qué puede hacer. Los objetos son los productos concretos que el usuario registra al ejecutar el programa (por ejemplo, un cuaderno, un lápiz y un borrador), creados a partir de ese molde, cada uno con sus propios valores de código, nombre, precio y existencia. Una sola clase puede generar muchos objetos.

**2. ¿Qué problema se evita al declarar los atributos como privados?**
Se evita que cualquier parte del programa cambie los datos directamente y deje el objeto en un estado inválido, como un precio negativo, un nombre vacío o una existencia menor que cero. Al ser privados, los cambios solo pasan por las propiedades y métodos de la clase, que validan cada dato antes de aceptarlo.

**3. ¿En qué otro sistema aplicarías el encapsulamiento?**
En un sistema bancario: el saldo de una cuenta debe ser privado y solo modificarse con `depositar` y `retirar`, que impiden retirar más dinero del disponible o depositar montos negativos. También aplica en notas de estudiantes, inventarios de farmacia o reservas de un hotel.

## Tecnologías

- C# / .NET
- Visual Studio Community
- Git y GitHub
