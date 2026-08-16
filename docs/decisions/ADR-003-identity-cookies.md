# ADR-003: Identity y cookies

**Contexto**: La web y API viven en la misma aplicacion y requieren roles seguros.

**Decision**: ASP.NET Core Identity con cookies seguras, bloqueo temporal y autorizacion por recurso.

**Consecuencias**: Se reutilizan mecanismos de plataforma y no se almacenan contrasenas propias.

**Alternativas descartadas**: JWT y proveedores externos sin clientes separados ni requisito de SSO.
