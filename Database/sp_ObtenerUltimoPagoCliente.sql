-- =====================================================================
-- GymMTZ: obtiene el monto del último pago registrado de un socio.
-- Ejecutar este script en la base de datos de la aplicación.
--
-- Contrato esperado por C# (GymApp.DAO.AccesoDAO.ObtenerUltimoPago):
--   @fiCliente  -> ID del cliente
--   Monto       -> decimal (fiMontoVenta)
--   Fecha       -> datetime (fdFechaVenta)
--
-- Tablas usadas:
--   membresia_cliente: fiCliente, fiMembresia, fiVenta, fdFechaInicio,
--                      fdFechaVencimiento, flEstado
--   ventas:            fiVenta, fiCliente, fdFechaVenta, fiMontoVenta,
--                      fiVendedor
-- =====================================================================

IF OBJECT_ID(N'dbo.sp_ObtenerUltimoPagoCliente', N'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_ObtenerUltimoPagoCliente;
GO

CREATE PROCEDURE dbo.sp_ObtenerUltimoPagoCliente
    @fiCliente INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Último pago de membresía del socio (se relaciona la venta con
    -- membresia_cliente a través de fiVenta).
    -- No se filtra por flEstado para que también se encuentre el pago de
    -- membresías vencidas (caso típico de renovación en el checador).
    SELECT TOP (1)
        v.fiMontoVenta AS Monto,
        v.fdFechaVenta AS Fecha
    FROM dbo.membresia_cliente AS mc
    INNER JOIN dbo.ventas AS v
        ON v.fiVenta = mc.fiVenta
    WHERE mc.fiCliente = @fiCliente
    ORDER BY v.fdFechaVenta DESC, v.fiVenta DESC;
END
GO
