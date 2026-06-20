-- ==========================================
-- SCRIPT DE INICIALIZACIÓN DE BASE DE DATOS
-- PROYECTO: Ecología Integral (Fase 3 / Fase 4)
-- MOTOR: PostgreSQL (Local / LAN)
-- ==========================================

-- 1. Eliminar tablas existentes (en orden inverso de dependencia para evitar conflictos)
DROP TABLE IF EXISTS SEGUIMIENTO CASCADE;
DROP TABLE IF EXISTS EVIDENCIA CASCADE;
DROP TABLE IF EXISTS REQUERIMIENTO CASCADE;
DROP TABLE IF EXISTS USUARIO CASCADE;

-- ==========================================
-- TABLA: USUARIO
-- ==========================================
CREATE TABLE USUARIO (
    idUsuario VARCHAR(15) NOT NULL,
    nombre VARCHAR(100) NOT NULL DEFAULT 'S/N',
    apellido VARCHAR(100) NOT NULL DEFAULT 'S/A',
    correo VARCHAR(150) NOT NULL UNIQUE DEFAULT 'S/C',
    telefono VARCHAR(20) NOT NULL DEFAULT 'S/T',
    rol VARCHAR(50) NOT NULL DEFAULT 'Personal Operativo',
    estado VARCHAR(20) NOT NULL DEFAULT 'Activo',
    contrasenaHash VARCHAR(255) NOT NULL DEFAULT 'S/P', -- Almacena la clave cifrada (BCrypt)
    fechaRegistro TIMESTAMP NOT NULL DEFAULT NOW(),
    
    CONSTRAINT PK_Usuario PRIMARY KEY (idUsuario),
    CONSTRAINT CK_Usuario_Rol CHECK (rol IN ('Administrador', 'Personal Operativo')),
    CONSTRAINT CK_Usuario_Estado CHECK (estado IN ('Activo', 'Inactivo'))
);

-- ==========================================
-- TABLA: REQUERIMIENTO
-- ==========================================
CREATE TABLE REQUERIMIENTO (
    idRequerimiento VARCHAR(15) NOT NULL,
    fechaRequerimiento TIMESTAMP NOT NULL DEFAULT NOW(),
    titulo VARCHAR(150) NOT NULL DEFAULT 'S/N',
    descripcion VARCHAR(1000) NOT NULL DEFAULT 'S/D',
    categoria VARCHAR(50) NOT NULL DEFAULT 'Otros',
    prioridad VARCHAR(20) NOT NULL DEFAULT 'Media',
    ubicacion VARCHAR(150) NOT NULL DEFAULT 'S/U',
    estado VARCHAR(20) NOT NULL DEFAULT 'Pendiente',
    fechaEstado TIMESTAMP NOT NULL DEFAULT NOW(),
    idUsuario VARCHAR(15) NOT NULL,
    
    CONSTRAINT PK_Requerimiento PRIMARY KEY (idRequerimiento),
    CONSTRAINT FK_Requerimiento_Usuario FOREIGN KEY (idUsuario) REFERENCES USUARIO(idUsuario),
    CONSTRAINT CK_Req_Categoria CHECK (categoria IN ('Infraestructura', 'Mantenimiento', 'Limpieza', 'Cocina', 'Suministros', 'Otros')),
    CONSTRAINT CK_Req_Prioridad CHECK (prioridad IN ('Alta', 'Media', 'Baja')),
    CONSTRAINT CK_Req_Estado CHECK (estado IN ('Pendiente', 'En Proceso', 'Resuelto', 'Cancelado'))
);

-- ==========================================
-- TABLA: EVIDENCIA
-- ==========================================
CREATE TABLE EVIDENCIA (
    idEvidencia VARCHAR(15) NOT NULL,
    idRequerimiento VARCHAR(15) NOT NULL,
    tipoEvidencia VARCHAR(50) NOT NULL DEFAULT 'Foto',
    rutaArchivo VARCHAR(500) NOT NULL DEFAULT 'S/R', -- Ruta absoluta en red local (ej: \\servidor-local\evidencias\EVI001.jpg)
    descripcion VARCHAR(250) NOT NULL DEFAULT 'S/D',
    momentoEvidencia VARCHAR(20) NOT NULL DEFAULT 'Inicial',
    fechaRegistro TIMESTAMP NOT NULL DEFAULT NOW(),
    idUsuario VARCHAR(15) NOT NULL,
    
    CONSTRAINT PK_Evidencia PRIMARY KEY (idEvidencia),
    CONSTRAINT FK_Evidencia_Requerimiento FOREIGN KEY (idRequerimiento) REFERENCES REQUERIMIENTO(idRequerimiento) ON DELETE CASCADE,
    CONSTRAINT FK_Evidencia_Usuario FOREIGN KEY (idUsuario) REFERENCES USUARIO(idUsuario),
    CONSTRAINT CK_Evidencia_Tipo CHECK (tipoEvidencia IN ('Foto', 'Documento')),
    CONSTRAINT CK_Evidencia_Momento CHECK (momentoEvidencia IN ('Inicial', 'Cierre'))
);

-- ==========================================
-- TABLA: SEGUIMIENTO (Asignaciones e Historial)
-- ==========================================
CREATE TABLE SEGUIMIENTO (
    idSeguimiento VARCHAR(15) NOT NULL,
    idRequerimiento VARCHAR(15) NOT NULL,
    idUsuarioAsignado VARCHAR(15) NOT NULL,
    estadoAsignacion VARCHAR(20) NOT NULL DEFAULT 'Asignado',
    observacion VARCHAR(1000) NOT NULL DEFAULT 'S/O',
    fechaAsignacion TIMESTAMP NOT NULL DEFAULT NOW(),
    fechaActualizacion TIMESTAMP NOT NULL DEFAULT NOW(),
    
    CONSTRAINT PK_Seguimiento PRIMARY KEY (idSeguimiento),
    CONSTRAINT FK_Seguimiento_Requerimiento FOREIGN KEY (idRequerimiento) REFERENCES REQUERIMIENTO(idRequerimiento) ON DELETE CASCADE,
    CONSTRAINT FK_Seguimiento_Usuario FOREIGN KEY (idUsuarioAsignado) REFERENCES USUARIO(idUsuario),
    CONSTRAINT CK_Seg_Estado CHECK (estadoAsignacion IN ('Asignado', 'En Proceso', 'Resuelto', 'Cancelado'))
);


-- ==========================================
-- INSERCIÓN DE DATOS INICIALES (SEMILLA)
-- ==========================================

-- Contraseñas BCrypt por defecto:
-- admin123  ->  $2a$12$K1dJ7a8.rR2ZgZ62k/4.DeF60B8Z7s4G1U9oR2h8d5O8U7L1r7r2S
-- user123   ->  $2a$12$m7bQG6P.iB/qG.oP7m6TGe.e5d8k3V.1tYm/Z8y1Q2m3t.oR3hL3m

INSERT INTO USUARIO (idUsuario, nombre, apellido, correo, telefono, rol, estado, contrasenaHash)
VALUES 
('USR001', 'Paula', 'Coronel', 'paula.coronel@puce.edu.ec', '0991234567', 'Administrador', 'Activo', '$2a$12$K1dJ7a8.rR2ZgZ62k/4.DeF60B8Z7s4G1U9oR2h8d5O8U7L1r7r2S'),
('USR002', 'Mateo', 'Torres', 'mateo.torres@puce.edu.ec', '0997654321', 'Personal Operativo', 'Activo', '$2a$12$m7bQG6P.iB/qG.oP7m6TGe.e5d8k3V.1tYm/Z8y1Q2m3t.oR3hL3m'),
('USR003', 'Kevin', 'Cepeda', 'kevin.cepeda@puce.edu.ec', '0990001122', 'Administrador', 'Activo', '$2a$12$K1dJ7a8.rR2ZgZ62k/4.DeF60B8Z7s4G1U9oR2h8d5O8U7L1r7r2S'),
('USR004', 'M', 'Rivera', 'mrrivera@puce.edu.ec', '0990000000', 'Administrador', 'Activo', '$2a$12$K1dJ7a8.rR2ZgZ62k/4.DeF60B8Z7s4G1U9oR2h8d5O8U7L1r7r2S');
