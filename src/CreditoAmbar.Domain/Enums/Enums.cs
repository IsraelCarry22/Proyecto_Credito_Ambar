namespace CreditoAmbar.Domain.Enums;

public enum EstadoSolicitud
{
    Pendiente,
    EnRevision,
    Aprobada,
    AprobadaMontoMenor,
    Rechazada
}

public enum EstadoCredito
{
    Activo,
    AlCorriente,
    ConAtraso,
    EnCastigo,
    Liquidado,
    Cancelado
}

public enum EstadoPago
{
    Pendiente,
    Pagado,
    PagadoConMulta,
    Fallido,
    Condonado
}

public enum TipoPago
{
    Normal,
    Castigo,
    Renovacion
}

public enum EstadoGarantia
{
    Libre,
    EnCredito,
    Entregada,
    Liberada
}

public enum TipoGarantia
{
    Electrodomestico,
    Joya,
    Vehiculo,
    Electronico,
    Otro
}

public enum MetodoPago
{
    Efectivo,
    Transferencia,
    Deposito
}

public enum TipoVivienda
{
    Propia,
    Rentada,
    Familiar,
    Otro
}