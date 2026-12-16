USE gstock
GO

CREATE VIEW creditp
AS 
SELECT        
idcr, 
dat, 
nclient, 
ref, 
SUM(mon) AS mon, 
SUM(res) AS res, 
SUM(ver) AS ver, 
ref_c, 
ref_c2, 
ref_c3
FROM            (SELECT DISTINCT idcr, mon, res, ver, dat, nclient, ref, ref_c, ref_c2, ref_c3, typ, tex, tim, paie
                           FROM            credit) AS credit
GROUP BY idcr, dat, nclient, ref, ref_c, ref_c2, ref_c3
GO

CREATE VIEW creditp1
AS 
   SELECT 
      Sum(credit.mon) AS mon, 
      Sum(credit.res) AS res, 
      Sum(credit.ver) AS ver, 
      credit.nclient, 
      credit.dat
   FROM credit
   GROUP BY credit.nclient, credit.dat
GO

CREATE VIEW creditp2
AS 
   SELECT Sum(credit.mon) AS mon, Sum(credit.ver) AS ver, Sum(credit.res) AS res, credit.nclient
   FROM credit
   GROUP BY credit.nclient
GO

CREATE VIEW creditp3
AS
SELECT        client.raison, client.nclient, creditp2.mon, creditp2.ver, creditp2.res,creditp2.mon + creditp2.res - creditp2.ver AS cred, client.tel, client.adr
FROM            client INNER JOIN
                         creditp2 ON client.nclient = creditp2.nclient
GO

CREATE VIEW creditf
AS 
   SELECT 
      fcredit.idcr, 
      fcredit.dat, 
      fcredit.nfour, 
      fcredit.ref, 
      Sum(fcredit.mon) AS mon, 
      Sum(fcredit.res) AS res, 
      Sum(fcredit.ver) AS ver
   FROM 
      (
         SELECT DISTINCT *
         FROM fcredit
      )  AS fcredit
   GROUP BY fcredit.idcr, fcredit.dat, fcredit.nfour, fcredit.ref
GO

CREATE VIEW fcreditp2
AS 
   SELECT Sum(fcredit.mon) AS mon, Sum(fcredit.ver) AS ver, Sum(fcredit.res) AS res, fcredit.nfour
   FROM fcredit
   GROUP BY fcredit.nfour
GO

CREATE VIEW fcreditp3
AS
SELECT   fournisseur.raison, fournisseur.nfour, fournisseur.raison AS Expr1, fournisseur.adr, fournisseur.tel, fcreditp2.mon, fcreditp2.ver, fcreditp2.res, 
                         fcreditp2.nfour AS Expr5
FROM         fournisseur INNER JOIN
                         fcreditp2 ON fournisseur.nfour = fcreditp2.nfour

GO

CREATE VIEW vaday
AS 
   SELECT 
      comptoir.nomp, 
      comptoir.dat, 
      comptoir.idref, 
      Sum(comptoir.rms) AS rms, 
      Sum(comptoir.qv) AS qv, 
      Sum(comptoir.uv) AS uv
   FROM 
      (
         SELECT DISTINCT *
         FROM comptoir
      )  AS comptoir
   GROUP BY comptoir.nomp, comptoir.dat, comptoir.idref
GO

CREATE VIEW hiscom
AS
SELECT        nomp, SUM(qv) AS qvt, dat, idref
FROM            commande
GROUP BY nomp, dat, idref
GO

CREATE VIEW hisent
AS
SELECT        nomp, SUM(qe) AS qet, dat, idref
FROM            entre
GROUP BY nomp, dat, idref
GO

CREATE VIEW V_RecF_Cal
AS
SELECT        SUM(facture.profi) AS Profi, SUM(facture.mont) AS Mon, SUM(cal.tva) AS tva, SUM(cal.rms) AS rms, facture.date_f, facture.typ
FROM            facture INNER JOIN
                         cal ON facture.nmr_f = cal.nmr_f
GROUP BY facture.date_f, facture.typ
GO

CREATE VIEW V_Cred_Cal
AS
SELECT        SUM(mon) AS mon, SUM(ver) AS ver, SUM(res) AS res, dat, typ
FROM            credit
GROUP BY dat, typ
GO


CREATE VIEW V_RecFC_Cal
AS
SELECT        SUM(facturec.mon) AS mon, SUM(facturec.profi) AS profi, SUM(cal.rms) AS rms, facturec.typ, facturec.date_fr, facturec.Etat
FROM            facturec INNER JOIN
                         cal ON facturec.nmr_fc = cal.nmr_fc
GROUP BY facturec.typ, facturec.date_fr, facturec.Etat
GO

CREATE VIEW V_RecCamSer_Cal
AS
SELECT        SUM(REMISE + gaz + pane + piece + REPAS + DIVERS) AS frai, SUM(REMISE) AS rems, dat
FROM            camser
GROUP BY dat
GO

CREATE VIEW V_RecB3_Cal
AS
SELECT        SUM(mont) AS mont, SUM(profi) AS profi, SUM(rms) AS rms, date_f
FROM            bon3
GROUP BY date_f
GO

CREATE VIEW V_RecB2_Cal
AS
SELECT        SUM(mont) AS mont, SUM(profi) AS profi, SUM(rms) AS rms, date_f
FROM            bon2
GROUP BY date_f
GO

CREATE VIEW V_RecB_Cal
AS
SELECT        SUM(mont) AS mont, SUM(profi) AS profi, SUM(rms) AS rms, date_f
FROM            bon
GROUP BY date_f
GO

CREATE VIEW V_RecR_Cal
AS
SELECT        SUM(recu.mont) AS mont, SUM(cal.tva) AS tva, SUM(cal.rms) AS rms, recu.date_r, recu.typ
FROM            cal INNER JOIN
                         recu ON cal.nmr_r = recu.nmr_r
GROUP BY recu.date_r, recu.typ
GO

CREATE VIEW V_CALF
AS
SELECT        SUM(facture.mont) AS mont, SUM(facture.profi) AS profi, SUM(facture.vers) AS vers, SUM(facture.rest) AS rest, facture.date_f, facture.typ2, SUM(cal.rms) AS rms
FROM            facture INNER JOIN
                         cal ON facture.nmr_f = cal.nmr_f
GROUP BY facture.date_f, facture.typ2
GO

CREATE VIEW V_TOP10A_Cal
AS
SELECT        nomp, SUM(qe) AS qe, SUM(ue) AS ue, SUM(mt) AS mt, SUM(mont) AS mont, idref, typ
FROM            entre
WHERE        (typ = 'bon')
GROUP BY nomp, idref, typ
GO

CREATE VIEW V_TOP10C_Cal
AS
SELECT        credit.nclient, SUM(credit.mon) AS mon, SUM(credit.res) AS res, SUM(credit.ver) AS ver, client.raison
FROM            credit INNER JOIN
                         client ON credit.nclient = client.nclient
GROUP BY credit.nclient, client.raison
GO

CREATE VIEW V_TOP10V_Cal
AS
SELECT        nomp, idref, SUM(mont) AS mont, SUM(profi) AS profi, SUM(qv) AS qv, SUM(uv) AS uv, SUM(mt) AS mt, typ
FROM            commande
WHERE        (typ = 'bon')
GROUP BY nomp, idref, typ
GO

CREATE VIEW VPhis2
AS
SELECT        TOP (100) PERCENT dbo.hisprod.day_e, dbo.hisprod.tim_e, dbo.hisprod.nom_e, dbo.product.desi
FROM            dbo.hisprod INNER JOIN
                         dbo.product ON dbo.hisprod.idref = dbo.product.idref
WHERE        (dbo.hisprod.tim_e <> '00:00')
ORDER BY dbo.hisprod.day_e DESC
GO

CREATE VIEW VPHis
AS
SELECT        dbo.recu.nmr_r, dbo.fournisseur.raison, dbo.recu.date_r, dbo.prodhis.tim, dbo.prodhis.qtr, dbo.prodhis.oldp, dbo.prodhis.qtt, dbo.prodhis.newp, dbo.prodhis.idref
FROM            dbo.recu INNER JOIN
                         dbo.prodhis ON dbo.recu.nmr_r = dbo.prodhis.nmr_r INNER JOIN
                         dbo.fournisseur ON dbo.recu.nfour = dbo.fournisseur.nfour

GO

CREATE VIEW V_FA_Credit2
AS
SELECT        dbo.client.nclient, SUM(dbo.facture.mont) AS mont, SUM(dbo.facture.vers) AS vers, SUM(dbo.facture.rest) AS rest, dbo.cal.rms, dbo.client.raison, dbo.facture.nclient AS Expr1
FROM            dbo.cal INNER JOIN
                         dbo.facture ON dbo.cal.nmr_f = dbo.facture.nmr_f CROSS JOIN
                         dbo.client
GROUP BY dbo.client.nclient, dbo.cal.rms, dbo.client.raison, dbo.facture.nclient
GO

CREATE VIEW V_FA_Credit
AS
SELECT        SUM(dbo.facture.mont) AS mont, SUM(dbo.facture.profi) AS profi, SUM(dbo.facture.vers) AS vers, SUM(dbo.facture.rest) AS rest, dbo.client.nclient, SUM(dbo.cal.rms) AS rms, dbo.facture.coun_f
FROM            dbo.client INNER JOIN
                         dbo.facture ON dbo.client.nclient = dbo.facture.nclient INNER JOIN
                         dbo.cal ON dbo.facture.nmr_f = dbo.cal.nmr_f
GROUP BY dbo.client.nclient, dbo.facture.coun_f
GO

CREATE VIEW VMFC
AS
SELECT        dbo.facture.nmr_f, dbo.facture.date_f, dbo.facture.date_t, dbo.facture.mont, dbo.facture.profi, dbo.facture.vers, dbo.facture.rest, dbo.facture.Etat, dbo.facture.typ, dbo.facture.ref, dbo.facture.bde, dbo.facture.stat, dbo.facture.tex, 
                         dbo.facture.proj, dbo.facture.typ2, dbo.facture.nom, dbo.facture.tim, dbo.facture.tim_e, dbo.facture.date_e, dbo.facture.nom_e, dbo.facture.paie, dbo.facture.ye, dbo.facture.liv, dbo.facture.nbr, dbo.facture.recep, dbo.cal.tva, 
                         dbo.cal.ttc, dbo.cal.charttc, dbo.cal.nmr_f AS Expr1, dbo.cal.tvan, dbo.cal.Remise, dbo.cal.rms, dbo.cal.dat, dbo.cal.tmbn, dbo.cal.tmbr, dbo.client.raison
FROM            dbo.cal INNER JOIN
                         dbo.facture ON dbo.cal.nmr_f = dbo.facture.nmr_f INNER JOIN
                         dbo.client ON dbo.facture.nclient = dbo.client.nclient
GO

CREATE VIEW V_Rec_PC
AS
SELECT        dbo.comptoir.nomp, dbo.comptoir.idref, SUM(dbo.comptoir.profi) AS profi, SUM(dbo.comptoir.mont) AS mont, SUM(dbo.comptoir.qv) AS qv, dbo.client.raison, dbo.client.nclient, dbo.comptoir.dat, dbo.product.mesu
FROM            dbo.bon INNER JOIN
                         dbo.client ON dbo.bon.nclient = dbo.client.nclient INNER JOIN
                         dbo.comptoir ON dbo.bon.nmr_f = dbo.comptoir.nmr_f INNER JOIN
                         dbo.product ON dbo.comptoir.idref = dbo.product.idref
GROUP BY dbo.comptoir.nomp, dbo.comptoir.idref, dbo.client.raison, dbo.client.nclient, dbo.comptoir.dat, dbo.product.mesu





