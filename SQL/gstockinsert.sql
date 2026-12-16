INSERT INTO account(Typ,nom,mdp,del)
        VALUES('ADMIN','CODDED','63049812coddedMe','0'),
        ('ADMIN','ADMIN','','1');

INSERT INTO cartf(nclient,ncoun,nbr,nmon,mon,act)
     VALUES('0001',0,0,0,0,0)

INSERT INTO client(nclient,raison)
     VALUES
           ('0001','CLIENTCOMPTOIR')

INSERT INTO cartf(nclient,ncoun,nbr,nmon,mon,act)
     VALUES('0002',0,0,0,0,0)

INSERT INTO client(nclient,raison)
     VALUES
           ('0002','CLIENTCOMPTOIR2')

INSERT INTO fournisseur(nfour,raison)
     VALUES
           ('0001','FOURNISSEUR')

INSERT INTO idnum(idf,idb,idc,ida,idr,idb2,idb3)
     VALUES(0,0,0,0,0,0,0)

INSERT INTO pref(idref,codeb,main)
     VALUES('D','D','1')

INSERT INTO product(idp,desi,barcod,idref,num)
     VALUES(-1,'DIVER','D','D',-1),
     (0,'','0','0',0);

INSERT INTO TFav(nom,btn)
     VALUES('FAV1','fav1'),
          ('FAV2','fav2'),
          ('FAV3','fav3'),
          ('FAV4','fav4'),
          ('FAV5','fav5'),
          ('FAV6','fav6'),
          ('FAV7','fav7'),
          ('FAV8','fav8'),
          ('FAV9','fav9'),
          ('FAV10','fav10'),
          ('FAV11','fav11'),
          ('FAV12','fav12'),
          ('FAV13','fav13'),
          ('FAV14','fav14'),
          ('FAV15','fav15'),
          ('FAV16','fav16');

INSERT INTO sett(tva,remise,remisecheck,vimg,aimg,cimg,rimg,vbar,abar,cbar,rbar,refcode,cbcode,refachat,ver,pf10,pf102,dest,minus,lock,sav,paper,uni,logo,tmb)
     VALUES(19,0,0,0,0,0,0,0,0,0,0,'','','','1',0,0,'1','0',0,'0','A4','No Unité','Oui',0)

INSERT INTO company(title,nom,adr,rc,mf,nart,tel)
     VALUES('Developpment de Logiciels & Se','CODDED','Cite El kafour, El Milia, Jijel.','20A 2269448 -18/00','','','0558618820')

INSERT INTO tabl(tablnbr,floor)
     VALUES('01','Etage 01'),
          ('02','Etage 01'),
          ('03','Etage 01'),
          ('04','Etage 01'),
          ('05','Etage 01'),
          ('06','Etage 01'),
          ('07','Etage 01'),
          ('08','Etage 01'),
          ('09','Etage 01'),
          ('10','Etage 01'),
          ('11','Etage 02'),
          ('12','Etage 02'),
          ('13','Etage 02'),
          ('14','Etage 02'),
          ('15','Etage 02'),
          ('16','Etage 02'),
          ('17','Etage 02'),
          ('18','Etage 02'),
          ('19','Etage 02'),
          ('20','Etage 02'),
          ('21','Etage 03'),
          ('22','Etage 03'),
          ('23','Etage 03'),
          ('24','Etage 03'),
          ('25','Etage 03'),
          ('26','Etage 03'),
          ('27','Etage 03'),
          ('28','Etage 03'),
          ('29','Etage 03'),
          ('30','Etage 03');


INSERT INTO tunit(Unit)
   VALUES     ('Pcs'),
('Carton'),
('G'),
('Kg'),
('ML'),
('L'),
('M'),
('M2'),
('Bidon'),
('Sac'),
('Rouleau'),
('Barre');

INSERT INTO trial(days)
   VALUES     (6);
