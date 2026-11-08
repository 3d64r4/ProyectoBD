   CREATE TABLE [dbo].[productos] (
       [idproducto]  INT             IDENTITY (1, 1) NOT NULL PRIMARY KEY,
       [producto]    NVARCHAR (100)  NOT NULL,
       [descripcion] NVARCHAR (255)  NULL,
       [cantidad]    INT             NOT NULL,
       [precio]      DECIMAL (10, 2) NOT NULL
   );