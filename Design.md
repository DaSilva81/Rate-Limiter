# Rate Limiter - Diseño y Arquitectura

## Overview

Este proyecto implementa un rate limiter basado en el algoritmo Token Bucket, permitiendo limitar la cantidad de operaciones que un usuario puede realizar en un período de tiempo.

## Arquitectura

El proyecto está dividido en dos capas principales:

### 1. Core
Contiene la lógica de negocio pura.

`TokenBucket`
- Implementa el algoritmo de rate limiting
- Maneja tokens, recarga y consumo
- Es thread-safe usando `lock`

### 2. Infrastructure
Encargada de la gestión de instancias de `TokenBucket`.

`ITokenBucketStore`
- Define el contrato para obtener o crear buckets

`InMemoryTokenBucketStore`
- Implementación en memoria usando `ConcurrentDictionary`
- Permite manejar múltiples usuarios (keys)

### 3. Program (App)
- Simula el uso del rate limiter
- Ejecuta pruebas simples en consola

## Decisiones de diseño

### Uso de Token Bucket

Se eligió `TokenBucket` porque:
- Permite bursts (ráfagas)
- Es simple de implementar
- Es ampliamente usado en sistemas reales

### Thread Safety

Se utiliza `lock (_lock)` para evitar problemas de concurrencia.