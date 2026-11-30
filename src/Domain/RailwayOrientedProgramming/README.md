# Railway Oriented Programming (ROP)

Implementación del patrón **Railway Oriented Programming (ROP)** para .NET mediante `Result<T>`.

Su objetivo es facilitar la composición de operaciones de negocio, encadenando validaciones y transformaciones, propagando errores, advertencias e información sin necesidad de utilizar excepciones para controlar los flujos de negocio esperados.

## Conceptos principales

### Result

`Result<T>` representa el resultado de una operación.

Contiene:

- **Value**: valor devuelto por la operación.
- **Messages**: colección de mensajes asociados al resultado.
- **IsSuccess**: indica si la operación ha finalizado correctamente.
- **IsFailure**: indica si la operación ha fallado.

Un resultado puede contener mensajes informativos o advertencias y seguir siendo satisfactorio.

Los mensajes se clasifican según su naturaleza:

- **Error**: representa un fallo que impide continuar la operación.
- **Warning**: representa una incidencia que no impide continuar.
- **Info**: proporciona información adicional sobre la ejecución.

La presencia de mensajes no implica necesariamente que el resultado sea fallido.

## Operadores ROP

### Map

Transforma el valor de un resultado satisfactorio sin modificar sus mensajes.

```csharp
Result<int> result = Result.Success(10);

Result<string> mapped = result.Map(x => x.ToString());
```

### Bind

Encadena una operación que devuelve otro resultado.

Si el resultado actual es fallido, la siguiente operación no se ejecuta y se propagan sus mensajes.

```csharp
Result<int> result = Result.Success(10);

Result<int> chained = result
    .Bind(x => ValidatePositive(x))
    .Bind(x => ValidateRange(x));
```

### MapAsync

Transforma de forma asíncrona el valor de un resultado satisfactorio.

```csharp
var result = Result.Success(10);

var mapped = await result.MapAsync(
    async x => await CalculateAsync(x));
```

### BindAsync

Encadena de forma asíncrona una operación que devuelve otro resultado.

```csharp
var result = Result.Success(10);

var chained = await result.BindAsync(
    async x => await ValidateAsync(x));
```

### Ensure

Incorpora una validación a la cadena de resultados.

Si el resultado ya es fallido, no ejecuta la validación. Si no se cumple la condición, incorpora los mensajes correspondientes.

```csharp
var result = Result.Success(10)
    .Ensure(
        x => x > 0,
        () => [Error.Create("El valor debe ser positivo")]);
```

### Tap

Ejecuta una acción sobre el valor de un resultado satisfactorio sin modificarlo.

Es útil para realizar efectos secundarios, como registrar información o actualizar estados.

```csharp
var result = Result.Success(10)
    .Tap(x => Console.WriteLine($"Valor: {x}"));
```

### TapAsync

Ejecuta de forma asíncrona una acción sobre el valor de un resultado satisfactorio sin modificarlo.

```csharp
var result = await Result.Success(10)
    .TapAsync(async x => await SaveLogAsync(x));
```

### Match

Ejecuta una función diferente según el estado del resultado.

Permite transformar ambos caminos en un único valor de salida.

```csharp
var message = result.Match(
    success => $"Resultado: {success}",
    failure => "La operación ha fallado");
```

### MatchAsync

Ejecuta de forma asíncrona una función diferente según el estado del resultado.

### Recover

Permite recuperar un resultado fallido mediante una operación alternativa.

```csharp
var result = GetValue()
    .Recover(() => Result.Success(0));
```

## Composición de operaciones

La principal ventaja de ROP es poder expresar un flujo de negocio como una secuencia de operaciones independientes.

Cada operación se ejecut