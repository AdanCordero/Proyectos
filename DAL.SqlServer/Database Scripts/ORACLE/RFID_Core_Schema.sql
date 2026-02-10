-- Generado por Oracle SQL Developer Data Modeler 19.2.0.182.1216
--   en:        2024-04-12 16:01:17 CLT
--   sitio:      Oracle Database 12c
--   tipo:      Oracle Database 12c



--DROP TABLE logs CASCADE CONSTRAINTS;

--DROP TABLE products CASCADE CONSTRAINTS;

--DROP TABLE roles CASCADE CONSTRAINTS;

--DROP TABLE settings CASCADE CONSTRAINTS;

--DROP TABLE uniquecodes CASCADE CONSTRAINTS;

--DROP TABLE users CASCADE CONSTRAINTS;

CREATE TABLE logs (
    id                   INTEGER NOT NULL,
    epc                  VARCHAR2(1024),
    readername           VARCHAR2(1024),
    readerhost           VARCHAR2(1024),
    readerport           INTEGER,
    readerantenna        VARCHAR2(1024),
    inventoryname        VARCHAR2(1024),
    rssi                 INTEGER,
    sense                VARCHAR2(1024),
    location             VARCHAR2(1024),
    observations         VARCHAR2(1024),
    systemobservations   VARCHAR2(1024),
    groupkey             VARCHAR2(1024),
    systemcreationdate   DATE NOT NULL,
    lastupdatedate       DATE,
    metadata             VARCHAR2(1024),
    isenable             CHAR(1) NOT NULL
);

ALTER TABLE logs ADD CONSTRAINT logs_pk PRIMARY KEY ( id );

CREATE TABLE products (
    id                   INTEGER NOT NULL,
    code                 VARCHAR2(1024) NOT NULL,
    description          VARCHAR2(1024) NOT NULL,
    last_reception       DATE NOT NULL,
    purchase_order       VARCHAR2(1024) NOT NULL,
    supplier             VARCHAR2(1024) NOT NULL,
    warehouse            VARCHAR2(1024) NOT NULL,
    code_subf            VARCHAR2(1024) NOT NULL,
    sub_family           VARCHAR2(1024) NOT NULL,
    systemcreationdate   DATE NOT NULL,
    metadata             VARCHAR2(1024),
    isenable             CHAR(1) NOT NULL
);

ALTER TABLE products ADD CONSTRAINT products_pk PRIMARY KEY ( id );

CREATE TABLE roles (
    id     INTEGER NOT NULL,
    name   VARCHAR2(1024)
);

ALTER TABLE roles ADD CONSTRAINT roles_pk PRIMARY KEY ( id );

CREATE TABLE settings (
    id                   INTEGER NOT NULL,
    key                  VARCHAR2(4000) NOT NULL,
    type                 VARCHAR2(4000) NOT NULL,
    data                 VARCHAR2(4000) NOT NULL,
    systemcreationdate   DATE NOT NULL,
    lastupdatedate       DATE,
    metadata             VARCHAR2(4000),
    isenable             CHAR(1) NOT NULL
);

ALTER TABLE settings ADD CONSTRAINT settings_pk PRIMARY KEY ( id );

CREATE TABLE uniquecodes (
    id                   INTEGER NOT NULL,
    epc                  VARCHAR2(1024) NOT NULL,
    product_id           INTEGER NOT NULL,
    fieldstring01        VARCHAR2(1024),
    fieldstring02        VARCHAR2(1024),
    fieldstring03        VARCHAR2(1024),
    fieldstring04        VARCHAR2(1024),
    fieldstring05        VARCHAR2(1024),
    fieldstring06        VARCHAR2(1024),
    fieldstring07        VARCHAR2(1024),
    fieldstring08        VARCHAR2(1024),
    fieldstring09        VARCHAR2(1024),
    fieldstring10        VARCHAR2(1024),
    fieldstring11        VARCHAR2(1024),
    fieldstring12        VARCHAR2(1024),
    fieldstring13        VARCHAR2(1024),
    fieldstring14        VARCHAR2(1024),
    fieldstring15        VARCHAR2(1024),
    fieldstring16        VARCHAR2(1024),
    fieldstring17        VARCHAR2(1024),
    fieldstring18        VARCHAR2(1024),
    fieldstring19        VARCHAR2(1024),
    fieldstring20        VARCHAR2(1024),
    fieldint01           INTEGER,
    fieldint02           INTEGER,
    fieldint03           INTEGER,
    fieldint04           INTEGER,
    fieldint05           INTEGER,
    fielddecimal01       NUMBER(18, 2),
    fielddecimal02       NUMBER(18, 2),
    fielddecimal03       NUMBER(18, 2),
    fielddecimal04       NUMBER(18, 2),
    fielddecimal05       NUMBER(18, 2),
    fielddatetime01      DATE,
    fielddatetime02      DATE,
    fielddatetime03      DATE,
    fielddatetime04      DATE,
    fielddatetime05      DATE,
    fieldbool01          CHAR(1),
    fieldbool02          CHAR(1),
    fieldbool03          CHAR(1),
    fieldbool04          CHAR(1),
    fieldbool05          CHAR(1),
    systemcreationdate   DATE NOT NULL,
    lastupdatedate       DATE,
    metadata             VARCHAR2(1024),
    isenable             CHAR(1) NOT NULL
);

ALTER TABLE uniquecodes ADD CONSTRAINT uniquecodes_pk PRIMARY KEY ( id );

CREATE TABLE users (
    id                   INTEGER NOT NULL,
    role_id              INTEGER NOT NULL,
    username             VARCHAR2(1024) NOT NULL,
    firstname            VARCHAR2(1024),
    lastname             VARCHAR2(1024),
    passwordhash         VARCHAR2(4000) NOT NULL,
    salt                 VARCHAR2(4000) NOT NULL,
    systemcreationdate   DATE NOT NULL,
    isenable             CHAR(1) NOT NULL
);

ALTER TABLE users ADD CONSTRAINT users_pk PRIMARY KEY ( id );

ALTER TABLE uniquecodes
    ADD CONSTRAINT uniquecodes_products_fk FOREIGN KEY ( product_id )
        REFERENCES products ( id );

ALTER TABLE users
    ADD CONSTRAINT users_roles_fk FOREIGN KEY ( role_id )
        REFERENCES roles ( id );



-- Informe de Resumen de Oracle SQL Developer Data Modeler: 
-- 
-- CREATE TABLE                             6
-- CREATE INDEX                             0
-- ALTER TABLE                              8
-- CREATE VIEW                              0
-- ALTER VIEW                               0
-- CREATE PACKAGE                           0
-- CREATE PACKAGE BODY                      0
-- CREATE PROCEDURE                         0
-- CREATE FUNCTION                          0
-- CREATE TRIGGER                           0
-- ALTER TRIGGER                            0
-- CREATE COLLECTION TYPE                   0
-- CREATE STRUCTURED TYPE                   0
-- CREATE STRUCTURED TYPE BODY              0
-- CREATE CLUSTER                           0
-- CREATE CONTEXT                           0
-- CREATE DATABASE                          0
-- CREATE DIMENSION                         0
-- CREATE DIRECTORY                         0
-- CREATE DISK GROUP                        0
-- CREATE ROLE                              0
-- CREATE ROLLBACK SEGMENT                  0
-- CREATE SEQUENCE                          0
-- CREATE MATERIALIZED VIEW                 0
-- CREATE MATERIALIZED VIEW LOG             0
-- CREATE SYNONYM                           0
-- CREATE TABLESPACE                        0
-- CREATE USER                              0
-- 
-- DROP TABLESPACE                          0
-- DROP DATABASE                            0
-- 
-- REDACTION POLICY                         0
-- TSDP POLICY                              0
-- 
-- ORDS DROP SCHEMA                         0
-- ORDS ENABLE SCHEMA                       0
-- ORDS ENABLE OBJECT                       0
-- 
-- ERRORS                                   0
-- WARNINGS                                 0
