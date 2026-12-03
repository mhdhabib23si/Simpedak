using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SIMPEDAK.Data;

#nullable disable

namespace SIMPEDAK.Migrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261126140000_ConvertIdsToUuid")]
    public partial class ConvertIdsToUuid : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
CREATE TABLE #UserMap (OldId nvarchar(20) NOT NULL PRIMARY KEY, NewId uniqueidentifier NOT NULL);
CREATE TABLE #AlatMap (OldId nvarchar(20) NOT NULL PRIMARY KEY, NewId uniqueidentifier NOT NULL);
CREATE TABLE #MasukMap (OldId nvarchar(20) NOT NULL PRIMARY KEY, NewId uniqueidentifier NOT NULL);
CREATE TABLE #PermintaanMap (OldId nvarchar(20) NOT NULL PRIMARY KEY, NewId uniqueidentifier NOT NULL);
CREATE TABLE #DistribusiMap (OldId nvarchar(20) NOT NULL PRIMARY KEY, NewId uniqueidentifier NOT NULL);

INSERT INTO #UserMap SELECT IdUser, NEWID() FROM dbo.Users;
INSERT INTO #AlatMap SELECT IdAlat, NEWID() FROM dbo.AlatKesehatans;
INSERT INTO #MasukMap SELECT IdMasuk, NEWID() FROM dbo.BarangMasuks;
INSERT INTO #PermintaanMap SELECT IdPermintaan, NEWID() FROM dbo.Permintaans;
INSERT INTO #DistribusiMap SELECT IdDistribusi, NEWID() FROM dbo.Distribusis;

ALTER TABLE dbo.BarangMasuks DROP CONSTRAINT FK_BarangMasuks_AlatKesehatans_IdAlat;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT FK_Permintaans_AlatKesehatans_IdAlat;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT FK_Permintaans_Users_IdUser;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT FK_Distribusis_Permintaans_IdPermintaan;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT FK_Distribusis_Users_IdUser;

DROP INDEX IX_BarangMasuks_IdAlat ON dbo.BarangMasuks;
DROP INDEX IX_Distribusis_IdPermintaan ON dbo.Distribusis;
DROP INDEX IX_Distribusis_IdUser ON dbo.Distribusis;
DROP INDEX IX_Permintaans_IdAlat ON dbo.Permintaans;
DROP INDEX IX_Permintaans_IdUser ON dbo.Permintaans;

ALTER TABLE dbo.BarangMasuks DROP CONSTRAINT PK_BarangMasuks;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT PK_Distribusis;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT PK_Permintaans;
ALTER TABLE dbo.AlatKesehatans DROP CONSTRAINT PK_AlatKesehatans;
ALTER TABLE dbo.Users DROP CONSTRAINT PK_Users;

ALTER TABLE dbo.Users ALTER COLUMN IdUser nvarchar(36) NOT NULL;
ALTER TABLE dbo.AlatKesehatans ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdMasuk nvarchar(36) NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdPermintaan nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdUser nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdDistribusi nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdPermintaan nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdUser nvarchar(36) NOT NULL;

UPDATE x SET IdAlat = m.NewId FROM dbo.BarangMasuks x JOIN #AlatMap m ON CONVERT(nvarchar(20), x.IdAlat) = m.OldId;
UPDATE x SET IdAlat = m.NewId FROM dbo.Permintaans x JOIN #AlatMap m ON CONVERT(nvarchar(20), x.IdAlat) = m.OldId;
UPDATE x SET IdUser = m.NewId FROM dbo.Permintaans x JOIN #UserMap m ON CONVERT(nvarchar(20), x.IdUser) = m.OldId;
UPDATE x SET IdPermintaan = m.NewId FROM dbo.Distribusis x JOIN #PermintaanMap m ON CONVERT(nvarchar(20), x.IdPermintaan) = m.OldId;
UPDATE x SET IdUser = m.NewId FROM dbo.Distribusis x JOIN #UserMap m ON CONVERT(nvarchar(20), x.IdUser) = m.OldId;

UPDATE x SET IdUser = m.NewId FROM dbo.Users x JOIN #UserMap m ON CONVERT(nvarchar(20), x.IdUser) = m.OldId;
UPDATE x SET IdAlat = m.NewId FROM dbo.AlatKesehatans x JOIN #AlatMap m ON CONVERT(nvarchar(20), x.IdAlat) = m.OldId;
UPDATE x SET IdMasuk = m.NewId FROM dbo.BarangMasuks x JOIN #MasukMap m ON CONVERT(nvarchar(20), x.IdMasuk) = m.OldId;
UPDATE x SET IdPermintaan = m.NewId FROM dbo.Permintaans x JOIN #PermintaanMap m ON CONVERT(nvarchar(20), x.IdPermintaan) = m.OldId;
UPDATE x SET IdDistribusi = m.NewId FROM dbo.Distribusis x JOIN #DistribusiMap m ON CONVERT(nvarchar(20), x.IdDistribusi) = m.OldId;

ALTER TABLE dbo.Users ALTER COLUMN IdUser uniqueidentifier NOT NULL;
ALTER TABLE dbo.AlatKesehatans ALTER COLUMN IdAlat uniqueidentifier NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdMasuk uniqueidentifier NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdAlat uniqueidentifier NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdPermintaan uniqueidentifier NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdUser uniqueidentifier NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdAlat uniqueidentifier NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdDistribusi uniqueidentifier NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdPermintaan uniqueidentifier NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdUser uniqueidentifier NOT NULL;

ALTER TABLE dbo.Users ADD CONSTRAINT PK_Users PRIMARY KEY (IdUser);
ALTER TABLE dbo.AlatKesehatans ADD CONSTRAINT PK_AlatKesehatans PRIMARY KEY (IdAlat);
ALTER TABLE dbo.BarangMasuks ADD CONSTRAINT PK_BarangMasuks PRIMARY KEY (IdMasuk);
ALTER TABLE dbo.Permintaans ADD CONSTRAINT PK_Permintaans PRIMARY KEY (IdPermintaan);
ALTER TABLE dbo.Distribusis ADD CONSTRAINT PK_Distribusis PRIMARY KEY (IdDistribusi);

CREATE INDEX IX_BarangMasuks_IdAlat ON dbo.BarangMasuks (IdAlat);
CREATE UNIQUE INDEX IX_Distribusis_IdPermintaan ON dbo.Distribusis (IdPermintaan);
CREATE INDEX IX_Distribusis_IdUser ON dbo.Distribusis (IdUser);
CREATE INDEX IX_Permintaans_IdAlat ON dbo.Permintaans (IdAlat);
CREATE INDEX IX_Permintaans_IdUser ON dbo.Permintaans (IdUser);

ALTER TABLE dbo.BarangMasuks ADD CONSTRAINT FK_BarangMasuks_AlatKesehatans_IdAlat FOREIGN KEY (IdAlat) REFERENCES dbo.AlatKesehatans (IdAlat) ON DELETE NO ACTION;
ALTER TABLE dbo.Permintaans ADD CONSTRAINT FK_Permintaans_AlatKesehatans_IdAlat FOREIGN KEY (IdAlat) REFERENCES dbo.AlatKesehatans (IdAlat) ON DELETE NO ACTION;
ALTER TABLE dbo.Permintaans ADD CONSTRAINT FK_Permintaans_Users_IdUser FOREIGN KEY (IdUser) REFERENCES dbo.Users (IdUser) ON DELETE NO ACTION;
ALTER TABLE dbo.Distribusis ADD CONSTRAINT FK_Distribusis_Permintaans_IdPermintaan FOREIGN KEY (IdPermintaan) REFERENCES dbo.Permintaans (IdPermintaan) ON DELETE CASCADE;
ALTER TABLE dbo.Distribusis ADD CONSTRAINT FK_Distribusis_Users_IdUser FOREIGN KEY (IdUser) REFERENCES dbo.Users (IdUser) ON DELETE NO ACTION;");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
ALTER TABLE dbo.BarangMasuks DROP CONSTRAINT FK_BarangMasuks_AlatKesehatans_IdAlat;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT FK_Permintaans_AlatKesehatans_IdAlat;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT FK_Permintaans_Users_IdUser;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT FK_Distribusis_Permintaans_IdPermintaan;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT FK_Distribusis_Users_IdUser;
DROP INDEX IX_BarangMasuks_IdAlat ON dbo.BarangMasuks;
DROP INDEX IX_Distribusis_IdPermintaan ON dbo.Distribusis;
DROP INDEX IX_Distribusis_IdUser ON dbo.Distribusis;
DROP INDEX IX_Permintaans_IdAlat ON dbo.Permintaans;
DROP INDEX IX_Permintaans_IdUser ON dbo.Permintaans;
ALTER TABLE dbo.BarangMasuks DROP CONSTRAINT PK_BarangMasuks;
ALTER TABLE dbo.Distribusis DROP CONSTRAINT PK_Distribusis;
ALTER TABLE dbo.Permintaans DROP CONSTRAINT PK_Permintaans;
ALTER TABLE dbo.AlatKesehatans DROP CONSTRAINT PK_AlatKesehatans;
ALTER TABLE dbo.Users DROP CONSTRAINT PK_Users;

ALTER TABLE dbo.Users ALTER COLUMN IdUser nvarchar(36) NOT NULL;
ALTER TABLE dbo.AlatKesehatans ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdMasuk nvarchar(36) NOT NULL;
ALTER TABLE dbo.BarangMasuks ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdPermintaan nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdUser nvarchar(36) NOT NULL;
ALTER TABLE dbo.Permintaans ALTER COLUMN IdAlat nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdDistribusi nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdPermintaan nvarchar(36) NOT NULL;
ALTER TABLE dbo.Distribusis ALTER COLUMN IdUser nvarchar(36) NOT NULL;

ALTER TABLE dbo.Users ADD CONSTRAINT PK_Users PRIMARY KEY (IdUser);
ALTER TABLE dbo.AlatKesehatans ADD CONSTRAINT PK_AlatKesehatans PRIMARY KEY (IdAlat);
ALTER TABLE dbo.BarangMasuks ADD CONSTRAINT PK_BarangMasuks PRIMARY KEY (IdMasuk);
ALTER TABLE dbo.Permintaans ADD CONSTRAINT PK_Permintaans PRIMARY KEY (IdPermintaan);
ALTER TABLE dbo.Distribusis ADD CONSTRAINT PK_Distribusis PRIMARY KEY (IdDistribusi);
CREATE INDEX IX_BarangMasuks_IdAlat ON dbo.BarangMasuks (IdAlat);
CREATE UNIQUE INDEX IX_Distribusis_IdPermintaan ON dbo.Distribusis (IdPermintaan);
CREATE INDEX IX_Distribusis_IdUser ON dbo.Distribusis (IdUser);
CREATE INDEX IX_Permintaans_IdAlat ON dbo.Permintaans (IdAlat);
CREATE INDEX IX_Permintaans_IdUser ON dbo.Permintaans (IdUser);
ALTER TABLE dbo.BarangMasuks ADD CONSTRAINT FK_BarangMasuks_AlatKesehatans_IdAlat FOREIGN KEY (IdAlat) REFERENCES dbo.AlatKesehatans (IdAlat) ON DELETE NO ACTION;
ALTER TABLE dbo.Permintaans ADD CONSTRAINT FK_Permintaans_AlatKesehatans_IdAlat FOREIGN KEY (IdAlat) REFERENCES dbo.AlatKesehatans (IdAlat) ON DELETE NO ACTION;
ALTER TABLE dbo.Permintaans ADD CONSTRAINT FK_Permintaans_Users_IdUser FOREIGN KEY (IdUser) REFERENCES dbo.Users (IdUser) ON DELETE NO ACTION;
ALTER TABLE dbo.Distribusis ADD CONSTRAINT FK_Distribusis_Permintaans_IdPermintaan FOREIGN KEY (IdPermintaan) REFERENCES dbo.Permintaans (IdPermintaan) ON DELETE CASCADE;
ALTER TABLE dbo.Distribusis ADD CONSTRAINT FK_Distribusis_Users_IdUser FOREIGN KEY (IdUser) REFERENCES dbo.Users (IdUser) ON DELETE NO ACTION;");
        }
    }
}
