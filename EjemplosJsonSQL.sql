/*
Json de referencia para contenido de AdditionalData:
{"priority": "medium", "dueDate": "2026-04-30", "tags": ["angular", "net"]}

Con la data adicional se puede trabajar de muchas maneras. Puede ser trabajada en DTOs, por tomar un ejemplo.
*/


-- Trae todos los registros activos con datos adicionales válido
SELECT 
	*
FROM dbo.Tasks t WITH(NOLOCK)
WHERE ISJSON(t.AdditionalData) = 1 AND t.Active = 1;

-- Filtra prioridades
SELECT 
    t.Title,
    JSON_VALUE(t.AdditionalData, '$.priority') AS Priority
FROM dbo.Tasks t WITH(NOLOCK)
WHERE ISJSON(t.AdditionalData) = 1 AND t.Active = 1;