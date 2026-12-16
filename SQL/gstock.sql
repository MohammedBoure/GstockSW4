CREATE TABLE account(
	ID int IDENTITY(1,1) NOT NULL,
	Typ nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	mdp nvarchar(50) NULL,
	del nvarchar(1) NULL,
 CONSTRAINT account_PK PRIMARY KEY (ID) 
)


CREATE TABLE activation(
	ida int IDENTITY(1,1) NOT NULL,
	activationcode nvarchar(50) NULL,
	pc nvarchar(50) NULL,
	ncaisse smallint NULL,
	datact datetime NULL,
 CONSTRAINT activation_PK PRIMARY KEY (ida) 
)

CREATE TABLE alert(
	id int IDENTITY(1,1) NOT NULL,
	acti nvarchar(1) NULL,
	typlert nvarchar(50) NULL,
	jours int NULL,
	alrt int NULL,
	datIN datetime NULL,
	datcred datetime NULL,
	nclient nvarchar(50) NULL,
	nfour nvarchar(50) NULL,
	idca nvarchar(50) NULL,
	idcr int NULL,
 CONSTRAINT alert_PK PRIMARY KEY (id) 
)

CREATE TABLE attent(
	id int IDENTITY(1,1) NOT NULL,
	nmr_f nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
	nmr_b nvarchar(50) NULL,
	nmr_b2 nvarchar(50) NULL,
	nmr_b3 nvarchar(50) NULL,
	nmr_fc nvarchar(50) NULL,
	poste nvarchar(50) NULL,
	occup nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	typ nvarchar(50) NULL,
 CONSTRAINT attent_PK PRIMARY KEY (id) 
)

CREATE TABLE avoire(
	nmr_a nvarchar(50) NOT NULL,
	ida int NOT NULL,
	coun_a int IDENTITY(1,1) NOT NULL,
	nmr_f nvarchar(50) NULL,
	date_a datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	nom_e nvarchar(50) NULL,
	add2 nvarchar(50) NULL,
	
 CONSTRAINT avoire_PK PRIMARY KEY (nmr_a) 
)

CREATE TABLE bon(
	nmr_f nvarchar(50) NOT NULL,
	idf int NOT NULL,
	date_f datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	coun_f int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	rems money NULL,
	add2 nvarchar(255) NULL,
	rms money NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	tablnbr nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	date_e datetime NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	nbr int NULL,
	
 CONSTRAINT bon_PK PRIMARY KEY (nmr_f) 
)

CREATE TABLE bon2(
	nmr_f nvarchar(50) NOT NULL,
	idf int NOT NULL,
	date_f datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	coun_f int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	rems money NULL,
	add2 nvarchar(255) NULL,
	rms money NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	tablnbr nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	date_e datetime NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	nbr int NULL,
	
 CONSTRAINT bon2_PK PRIMARY KEY (nmr_f) 
)


CREATE TABLE bon3(
	nmr_f nvarchar(50) NOT NULL,
	idf int NOT NULL,
	date_f datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	coun_f int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	rems money NULL,
	add2 nvarchar(255) NULL,
	rms money NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	tablnbr nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	date_e datetime NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	nbr int NULL,
	
 CONSTRAINT bon3_PK PRIMARY KEY (nmr_f) 
)

CREATE TABLE caisse(
	id int IDENTITY(1,1) NOT NULL,
	nm nvarchar(60) NULL,
	typ nvarchar(50) NULL,
	mon money NULL,
	dat datetime NULL,
	tex nvarchar(255) NULL,
	ref nvarchar(50) NULL,
	ref_c nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	nmr_f nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
	nmr_fc nvarchar(50) NULL,
	nmr_c nvarchar(50) NULL,
	ncaisse smallint NULL,
 CONSTRAINT caisse_PK PRIMARY KEY (id) 
)

CREATE TABLE cal(
	idt int IDENTITY(1,1) NOT NULL,
	tva money NULL,
	ttc money NULL,
	charttc nvarchar(255) NULL,
	nmr_f nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
	nmr_fc nvarchar(50) NULL,
	tvan float NULL,
	Remise float NULL,
	rms money NULL,
	dat datetime NULL,
	nmr_a nvarchar(50) NULL,
	tmbn float NULL,
	tmbr money NULL,
	
 CONSTRAINT cal_PK PRIMARY KEY (idt) 
)

CREATE TABLE camion(
	idca nvarchar(50) NOT NULL,
	matricule nvarchar(50) NULL,
	driver nvarchar(50) NULL,
	seller nvarchar(50) NULL,
	teld nvarchar(50) NULL,
	tels nvarchar(50) NULL,
	tel nvarchar(50) NULL,
	rc nvarchar(50) NULL,
	mf nvarchar(50) NULL,
	ai nvarchar(50) NULL,
	nb int NULL,
	mob1 nvarchar(50) NULL,
	mob2 nvarchar(50) NULL,
	adr2 nvarchar(255) NULL,
	emailp nvarchar(50) NULL,
	emailw nvarchar(50) NULL,
	websit nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	pic1 nvarchar(150) NULL,
 CONSTRAINT camion_PK PRIMARY KEY (idca) 
)

CREATE TABLE camser(
	id int IDENTITY(1,1) NOT NULL,
	gaz money NULL,
	pane money NULL,
	piece money NULL,
	idca nvarchar(50) NULL,
	nmr_fc nvarchar(50) NULL,
	REPAS money NULL,
	DIVERS money NULL,
	REMISE money NULL,
	dat datetime NULL,
	tex nvarchar(255) NULL,
 CONSTRAINT camser_PK PRIMARY KEY (id) 
)

CREATE TABLE cartf(
	id int IDENTITY(1,1) NOT NULL,
	nclient nvarchar(50) NULL,
	ncoun int NULL,
	nbr int NULL,
	nmon money NULL,
	mon money NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
	act bit NULL,
	
 CONSTRAINT cartf_PK PRIMARY KEY (id) 
)

CREATE TABLE ccredit(
	idcr int IDENTITY(1,1) NOT NULL,
	mon money NULL,
	res money NULL,
	ver money NULL,
	dat datetime NULL,
	idca nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	ecart money NULL,
	paie nvarchar(50) NULL,
 CONSTRAINT ccredit_PK PRIMARY KEY (idcr) 
)

CREATE TABLE charge(
	idch int IDENTITY(1,1) NOT NULL,
	nompc nvarchar(255) NULL,
	pc money NULL,
	qc float NULL,
	uc float NULL,
	mt float NULL,
	montc money NULL,
	profic money NULL,
	nmr_fc nvarchar(50) NULL,
	nbrc int NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT charge_PK PRIMARY KEY (idch) 
)

CREATE TABLE client(
	nclient nvarchar(50) NOT NULL,
	raison nvarchar(255) NULL,
	typ nvarchar(30) NULL,
	adr nvarchar(255) NULL,
	tel nvarchar(50) NULL,
	rc nvarchar(50) NULL,
	mf nvarchar(50) NULL,
	ver money NULL,
	res money NULL,
	mon money NULL,
	nf int NULL,
	nb int NULL,
	ai nvarchar(50) NULL,
	nr int NULL,
	na int NULL,
	np int NULL,
	nc int NULL,
	mob1 nvarchar(50) NULL,
	mob2 nvarchar(50) NULL,
	adr2 nvarchar(255) NULL,
	emailp nvarchar(50) NULL,
	emailw nvarchar(50) NULL,
	websit nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	pic1 nvarchar(150) NULL,
	fax nvarchar(50) NULL,
	stt nvarchar(50) NULL,
	bnq nvarchar(255) NULL,
	typbnq nvarchar(50) NULL,
	nis nvarchar(50) NULL,
	act nvarchar(255) NULL,
	act2 nvarchar(255) NULL,
	act3 nvarchar(255) NULL,
 CONSTRAINT client_PK PRIMARY KEY (nclient) 
)

CREATE TABLE commande(
	idc int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pv money NULL,
	qv float NULL,
	uv float NULL,
	mt float NULL,
	mont money NULL,
	profi money NULL,
	nmr_f nvarchar(50) NULL,
	nbr smallint NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rmsc float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	unim nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT commande_PK PRIMARY KEY (idc) 
)

CREATE TABLE company(
	id int IDENTITY(1,1) NOT NULL,
	title nvarchar(255) NULL,
	nom nvarchar(50) NULL,
	adr nvarchar(255) NULL,
	rc nvarchar(50) NULL,
	mf nvarchar(50) NULL,
	nart nvarchar(50) NULL,
	tel nvarchar(50) NULL,
	photo varbinary(max) NULL,
	photo2 varbinary(max) NULL,
	fax nvarchar(50) NULL,
	email nvarchar(50) NULL,
	website nvarchar(50) NULL,
	capital nvarchar(50) NULL,
	mob1 nvarchar(50) NULL,
	mob2 nvarchar(50) NULL,
	nis nvarchar(50) NULL,
	stt nvarchar(50) NULL,
	bnq nvarchar(255) NULL,
	typbnq nvarchar(255) NULL,
	startdat datetime NULL,
	
 CONSTRAINT company_PK PRIMARY KEY (id) 
)

CREATE TABLE comptoir(
	idc int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pv money NULL,
	qv float NULL,
	uv float NULL,
	mt float NULL,
	mont money NULL,
	profi money NULL,
	nmr_f nvarchar(50) NULL,
	nbr int NULL,
	idref nvarchar(50) NULL,
	cb nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	
 CONSTRAINT comptoir_PK PRIMARY KEY (idc) 
)

CREATE TABLE comptoir2(
	idc int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pv money NULL,
	qv float NULL,
	uv float NULL,
	mt float NULL,
	mont money NULL,
	profi money NULL,
	nmr_f nvarchar(50) NULL,
	nbr int NULL,
	idref nvarchar(50) NULL,
	cb nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	
 CONSTRAINT comptoir2_PK PRIMARY KEY (idc) 
)


CREATE TABLE comptoir3(
	idc int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pv money NULL,
	qv float NULL,
	uv float NULL,
	mt float NULL,
	mont money NULL,
	profi money NULL,
	nmr_f nvarchar(50) NULL,
	nbr int NULL,
	idref nvarchar(50) NULL,
	cb nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	
 CONSTRAINT comptoir3_PK PRIMARY KEY (idc) 
)

CREATE TABLE credit(
	idcr int IDENTITY(1,1) NOT NULL,
	mon money NULL,
	res money NULL,
	ver money NULL,
	dat datetime NULL,
	nclient nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	ref_c nvarchar(50) NULL,
	ref_c2 nvarchar(50) NULL,
	ref_c3 nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	tim nvarchar(50) NULL,
	paie nvarchar(50) NULL,
 CONSTRAINT credit_PK PRIMARY KEY (idcr) 
)

CREATE TABLE edit(
	id int IDENTITY(1,1) NOT NULL,
	nompm nvarchar(255) NULL,
	pm money NULL,
	qm float NULL,
	um float NULL,
	mt float NULL,
	montm money NULL,
	profim money NULL,
	nmr_f nvarchar(50) NULL,
	nmr_fc nvarchar(50) NULL,
	nmr_fr nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
	nmr_a nvarchar(50) NULL,
	nbr smallint NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	typ2 nvarchar(50) NULL,
	dat datetime NULL,
	rmsc float NULL,
	pv1 money NULL,
	pv2 money NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	unim nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT edit_PK PRIMARY KEY (id) 
)

CREATE TABLE entre(
	ide int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pe money NULL,
	qe float NULL,
	ue float NULL,
	mt money NULL,
	mont money NULL,
	nmr_r nvarchar(50) NULL,
	nbr int NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT entre_PK PRIMARY KEY (ide) 
)

CREATE TABLE facture(
	nmr_f nvarchar(50) NOT NULL,
	idf int NOT NULL,
	date_f datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nclient nvarchar(50) NULL,
	coun_f int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	proj nvarchar(255) NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	nom_e nvarchar(50) NULL,
	paie nvarchar(50) NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	recep nvarchar(50) NULL,
	nbr int NULL,
	nbrb int NULL,
	nbrp int NULL,
	nbra int NULL,
	
	
 CONSTRAINT facture_PK PRIMARY KEY (nmr_f) 
)

CREATE TABLE facturec(
	nmr_fc nvarchar(50) NOT NULL,
	idf int NOT NULL,
	count_fc int IDENTITY(1,1) NOT NULL,
	date_fc datetime NULL,
	date_fr datetime NULL,
	date_fct datetime NULL,
	date_frt datetime NULL,
	mont money NULL,
	profi money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	idca nvarchar(50) NULL,
	sin money NULL,
	sout money NULL,
	cr nvarchar(50) NULL,
	monr money NULL,
	mon money NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	timr nvarchar(50) NULL,
	timr_e nvarchar(50) NULL,
	date_e datetime NULL,
	date_er datetime NULL,
	nom_r nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	nom_er nvarchar(50) NULL,
	add4 nvarchar(50) NULL,
	paie nvarchar(50) NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	nbr int NULL,
	recep nvarchar(50) NULL,
	
 CONSTRAINT facturec_PK PRIMARY KEY (nmr_fc) 
)

CREATE TABLE fammi(
	id int IDENTITY(1,1) NOT NULL,
	fammi nvarchar(60) NULL,
 CONSTRAINT fammi_PK PRIMARY KEY (id) 
)

CREATE TABLE fammi2(
	id int IDENTITY(1,1) NOT NULL,
	fammi nvarchar(60) NULL,
 CONSTRAINT fammi2_PK PRIMARY KEY (id) 
)

CREATE TABLE fcredit(
	idcr int IDENTITY(1,1) NOT NULL,
	mon money NULL,
	res money NULL,
	ver money NULL,
	dat datetime NULL,
	nfour nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	tim nvarchar(50) NULL,
	paie nvarchar(50) NULL,
 CONSTRAINT fcredit_PK PRIMARY KEY (idcr) 
)

CREATE TABLE fournisseur(
	nfour nvarchar(50) NOT NULL,
	raison nvarchar(50) NULL,
	adr nvarchar(255) NULL,
	tel nvarchar(50) NULL,
	rc nvarchar(50) NULL,
	mf nvarchar(50) NULL,
	ver money NULL,
	res money NULL,
	mon money NULL,
	nf int NULL,
	nb int NULL,
	ai nvarchar(50) NULL,
	nr int NULL,
	mob1 nvarchar(50) NULL,
	mob2 nvarchar(50) NULL,
	adr2 nvarchar(50) NULL,
	emailp nvarchar(50) NULL,
	emailw nvarchar(50) NULL,
	websit nvarchar(50) NULL,
	compt nvarchar(255) NULL,
	pic1 nvarchar(150) NULL,
	fax nvarchar(50) NULL,
	stt nvarchar(50) NULL,
	bnq nvarchar(255) NULL,
	typbnq nvarchar(50) NULL,
	nis nvarchar(50) NULL,
	act nvarchar(255) NULL,
 CONSTRAINT fournisseur_PK PRIMARY KEY (nfour) 
)

CREATE TABLE frais(
	ID int IDENTITY(1,1) NOT NULL,
	desi nvarchar(100) NULL,
	Typ nvarchar(50) NULL,
	dat datetime NULL,
	qte float NULL,
	prix money NULL,
	mon money NULL,
	tim nvarchar(50) NULL,
	
 CONSTRAINT frais_PK PRIMARY KEY (ID) 
)

CREATE TABLE hisprod(
	ID int IDENTITY(1,1) NOT NULL,
	idref nvarchar(50) NULL,
	dayin datetime NULL,
	timin nvarchar(50) NULL,
	nomin nvarchar(50) NULL,
	day_e datetime NULL,
	tim_e nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
 CONSTRAINT hisprod_PK PRIMARY KEY (ID) 
)

CREATE TABLE idnum(
	id int IDENTITY(1,1) NOT NULL,
	idf int NULL,
	idb int NULL,
	idc int NULL,
	ida int NULL,
	idr int NULL,
	idb2 int NULL,
	idb3 int NULL,
	nbf int NULL,
	nbb int NULL,
	nbp int NULL,
	nba int NULL,
	nbc int NULL,
	nbrf int NULL,
	nbrb int NULL,
	dat datetime NULL,
	dat2 datetime NULL,
	dat3 datetime NULL,
 CONSTRAINT idnum_PK PRIMARY KEY (id) 
)


CREATE TABLE log(
	IDD int IDENTITY(1,1) NOT NULL,
	userr nvarchar(50) NULL,
	op nvarchar(255) NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	client nvarchar(50) NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
 CONSTRAINT log_PK PRIMARY KEY (IDD) 
)

CREATE TABLE pprop(
	idpp int IDENTITY(1,1) NOT NULL,
	idpr smallint NULL,
	idref nvarchar(50) NULL,
	nm nvarchar(255) NULL,
	qte float NULL,
	prix money NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
	
 CONSTRAINT pprop_PK PRIMARY KEY (idpp) 
)

CREATE TABLE pprop_s(
	id int IDENTITY(1,1) NOT NULL,
	nm nvarchar(255) NULL,
	qte float NULL,
	prix money NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
	idpp smallint NULL,
	
 CONSTRAINT pprop_s_PK PRIMARY KEY (id) 
)

CREATE TABLE pref(
	id int IDENTITY(1,1) NOT NULL,
	idref nvarchar(50) NULL,
	codeb nvarchar(50) NULL,
	main nvarchar(2) NULL,
 CONSTRAINT pref_PK PRIMARY KEY (id) 
)

CREATE TABLE pret(
	idc int IDENTITY(1,1) NOT NULL,
	nomp nvarchar(255) NULL,
	pv money NULL,
	qv float NULL,
	uv float NULL,
	mt float NULL,
	mont money NULL,
	profi money NULL,
	nmr_f nvarchar(50) NULL,
	nbr int NULL,
	idref nvarchar(50) NULL,
	cb nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat date NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	nmr_a nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e date NULL,	
 CONSTRAINT pret_PK PRIMARY KEY (idc) 
)

CREATE TABLE procas(
	idpc int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	nomp nvarchar(100) NULL,
	date_pc datetime NULL,
	ppc money NULL,
	qpc int NULL,
	upc int NULL,
	mtpc float NULL,
	mont money NULL,
	los money NULL,
	idref nvarchar(50) NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	unim nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT procas_PK PRIMARY KEY (idpc) 
)

CREATE TABLE prodhis(
	ID int IDENTITY(1,1) NOT NULL,
	idref nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
	qtr float NULL,
	qtt float NULL,
	oldp money NULL,
	newp money NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
	
 CONSTRAINT prodhis_PK PRIMARY KEY (ID) 
)

CREATE TABLE product(
	idp float NOT NULL,
	desi nvarchar(255) NULL,
	desiar nvarchar(255) NULL,
	typ nvarchar(50) NULL,
	mar nvarchar(50) NULL,
	pa money NULL,
	pu money NULL,
	pch money NULL,
	qt float NULL,
	qtmx float NULL,
	qtmn float NULL,
	qu smallint NULL,
	u float NULL,
	barcod nvarchar(50) NULL,
	casie nvarchar(1) NULL,
	ptv money NULL,
	rev nvarchar(50) NULL,
	alert float NULL,
	alertyn nvarchar(2) NULL,
	idref nvarchar(50) NULL,
	pat nvarchar(150) NULL,
	ton float NULL,
	refa nvarchar(50) NULL,
	num smallint NULL,
	disp nvarchar(1) NULL,
	mc float NULL,
	mu float NULL,
	mesu nvarchar(50) NULL,
	ps money NULL,
	compo nvarchar(max) NULL,
	etat nvarchar(50) NULL,
	minus nvarchar(1) NULL,
	fav nvarchar(2) NULL,
	phisyn nvarchar(2) NULL,
	keyy nvarchar(255) NULL,
	rmsp float NULL,
	destocker nvarchar(1) NULL,
	datexp datetime NULL,
	exp nvarchar(2) NULL,
	lot nvarchar(50) NULL,
	fab datetime NULL,
	typ2 nvarchar(50) NULL,
	daye datetime NULL,
	tim nvarchar(50) NULL,
	fam2 nvarchar(50) NULL,
	grou nvarchar(50) NULL,
	idpr smallint NULL,
	pr float NULL,
	pxc money NULL,
	ad1 nvarchar(50) NULL,
	ad2 nvarchar(50) NULL,
	price1 money NULL,
	price2 money NULL,
	mesu1 nvarchar(50) NULL,
	mesu2 nvarchar(50) NULL,
	mesu3 nvarchar(50) NULL,
	mesu4 nvarchar(50) NULL,
	
 CONSTRAINT product_PK PRIMARY KEY (idp) 
)

CREATE TABLE prop(
	idpr int IDENTITY(1,1) NOT NULL,
	idref nvarchar(50) NULL,
	barcod nvarchar(50) NULL,
	typ nvarchar(50) NULL,
 CONSTRAINT prop_PK PRIMARY KEY (idpr) 
)

CREATE TABLE recu(
	nmr_r nvarchar(50) NOT NULL,
	idr int NOT NULL,
	date_r datetime NULL,
	date_t datetime NULL,
	mont money NULL,
	vers money NULL,
	rest money NULL,
	Etat nvarchar(50) NULL,
	nfour nvarchar(50) NULL,
	count_r int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
	ref nvarchar(50) NULL,
	bde bit NULL,
	stat nvarchar(50) NULL,
	tex nvarchar(255) NULL,
	typ2 nvarchar(50) NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	date_e datetime NULL,
	nom_e nvarchar(50) NULL,
	add4 nvarchar(50) NULL,
	paie nvarchar(50) NULL,
	ye bit NULL,
	liv nvarchar(50) NULL,
	nbr int NULL,
	recep nvarchar(50) NULL,
	
 CONSTRAINT recu_PK PRIMARY KEY (nmr_r) 
)

CREATE TABLE recup(
	id int IDENTITY(1,1) NOT NULL,
	desi nvarchar(255) NULL,
	typ nvarchar(50) NULL,
	mon money NULL,
	per nvarchar(50) NULL,
	jrso nvarchar(50) NULL,
	dat datetime NULL,
	tim nvarchar(50) NULL,
	pernom nvarchar(100) NULL,
 CONSTRAINT recup_PK PRIMARY KEY (id) 
)

CREATE TABLE retour(
	idre int IDENTITY(1,1) NOT NULL,
	nompr nvarchar(255) NULL,
	pr money NULL,
	qr float NULL,
	ur float NULL,
	mt float NULL,
	montr money NULL,
	profir money NULL,
	nmr_fc nvarchar(50) NULL,
	nbrr int NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT retour_PK PRIMARY KEY (idre) 
)

CREATE TABLE rev(
	idrev int IDENTITY(1,1) NOT NULL,
	nclient nvarchar(11) NULL,
	desi nvarchar(60) NULL,
	dat datetime NULL,
	pv money NULL,
	qt int NULL,
	mont money NULL,
	px money NULL,
	ver int NULL,
 CONSTRAINT rev_PK PRIMARY KEY (idrev) 
)

CREATE TABLE sett(
	id int IDENTITY(1,1) NOT NULL,
	tva int NULL,
	remise int NULL,
	remisecheck bit NULL,
	vimg bit NULL,
	aimg bit NULL,
	cimg bit NULL,
	rimg bit NULL,
	vbar bit NULL,
	abar bit NULL,
	cbar bit NULL,
	rbar bit NULL,
	refcode nvarchar(50) NULL,
	cbcode nvarchar(50) NULL,
	refachat nvarchar(50) NULL,
	ver nvarchar(1) NULL,
	pf10 bit NULL,
	pf102 bit NULL,
	pf103 bit NULL,
	dest nvarchar(255) NULL,
	minus nvarchar(255) NULL,
	lock bit NULL,
	sav nvarchar(50) NULL,
	paper nvarchar(30) NULL,
	uni nvarchar(50) NULL,
	logo nvarchar(100) NULL,
	tmb int NULL,
	arfr bit NULL,
	
 CONSTRAINT sett_PK PRIMARY KEY (id) 
)

CREATE TABLE tabl(
	id int IDENTITY(1,1) NOT NULL,
	tablnbr nvarchar(30) NULL,
	floor nvarchar(50) NULL,
	comptoir nvarchar(2) NULL,
 CONSTRAINT tabl_PK PRIMARY KEY (id) 
)

CREATE TABLE TConnect(
	id nchar(50) NOT NULL,
	connec nvarchar(50) NULL,
	connecip nvarchar(50) NULL,
 CONSTRAINT PK_TConnect PRIMARY KEY (id) 
)

CREATE TABLE TFav(
	id int IDENTITY(1,1) NOT NULL,
	nom nvarchar(50) NULL,
	btn nvarchar(50) NULL,
 CONSTRAINT TFav_PK PRIMARY KEY (id) 
)

CREATE TABLE Tgroupe(
	id int IDENTITY(1,1) NOT NULL,
	groupp nvarchar(60) NULL,
 CONSTRAINT Tgroupe_PK PRIMARY KEY (id) 
)

CREATE TABLE TPhis(
	id int IDENTITY(1,1) NOT NULL,
	datexp datetime NULL,
	qte float NULL,
	idref nvarchar(50) NULL,
	nmr_r nvarchar(50) NULL,
 CONSTRAINT TPhis_PK PRIMARY KEY (id)
)

CREATE TABLE TProduct_H(
	idp float NOT NULL,
	desi nvarchar(255) NULL,
	desiar nvarchar(255) NULL,
	typ nvarchar(50) NULL,
	mar nvarchar(50) NULL,
	pa money NULL,
	pu money NULL,
	pch money NULL,
	qt float NULL,
	qtmx float NULL,
	qtmn float NULL,
	qu smallint NULL,
	u float NULL,
	barcod nvarchar(50) NULL,
	casie nvarchar(1) NULL,
	ptv money NULL,
	rev nvarchar(50) NULL,
	alert float NULL,
	alertyn nvarchar(2) NULL,
	idref nvarchar(50) NULL,
	pat nvarchar(150) NULL,
	ton float NULL,
	refa nvarchar(50) NULL,
	num smallint NULL,
	disp nvarchar(1) NULL,
	mc float NULL,
	mu float NULL,
	mesu nvarchar(50) NULL,
	ps money NULL,
	compo nvarchar(max) NULL,
	etat nvarchar(50) NULL,
	minus nvarchar(1) NULL,
	fav nvarchar(2) NULL,
	phisyn nvarchar(2) NULL,
	keyy nvarchar(255) NULL,
	rmsp float NULL,
	destocker nvarchar(1) NULL,
	datexp datetime NULL,
	exp nvarchar(2) NULL,
	lot nvarchar(50) NULL,
	fab datetime NULL,
	typ2 nvarchar(50) NULL,
	daye datetime NULL,
	tim nvarchar(50) NULL,
	fam2 nvarchar(50) NULL,
	grou nvarchar(50) NULL,
	idpr smallint NULL,
	pr float NULL,
	pxc money NULL,
	ad1 nvarchar(50) NULL,
	ad2 nvarchar(50) NULL,
	price1 money NULL,
	price2 money NULL,
	mesu1 nvarchar(50) NULL,
	mesu2 nvarchar(50) NULL,
	mesu3 nvarchar(50) NULL,
	mesu4 nvarchar(50) NULL,
	
 CONSTRAINT TProduct_H_PK PRIMARY KEY (idp) 
)

CREATE TABLE TPunit(
	id int IDENTITY(1,1) NOT NULL,
	unite nvarchar(50) NULL,
	gros money NULL,
	detail money NULL,
	mesure float NULL,
	idref nvarchar(50) NULL,
	cb nvarchar(50) NULL,
	defau nvarchar(2) NULL,
	
 CONSTRAINT TPunit_PK PRIMARY KEY (id) 
)

CREATE TABLE trial(
	id int IDENTITY(1,1) NOT NULL,
	days int NULL,
	datet datetime NULL,
 CONSTRAINT trial_PK PRIMARY KEY (id) 
)

CREATE TABLE tunit(
	id int IDENTITY(1,1) NOT NULL,
	Unit nvarchar(50) NULL,
 CONSTRAINT tunit_PK PRIMARY KEY (id) 
)

CREATE TABLE TClProj(
	id int IDENTITY(1,1) NOT NULL,
	Proj nchar(100) NULL,
	Duree nchar(50) NULL,
	Siite nchar(255) NULL,
	Dat_S datetime NULL,
	Tim_S nchar(50) NULL,
	Dat_E datetime NULL,
	Tim_E nchar(50) NULL,
	nclient nchar(50) NULL,
 CONSTRAINT PK_TClProj PRIMARY KEY (id)
 )

CREATE TABLE tvent(
	idtv int IDENTITY(1,1) NOT NULL,
	nompt nvarchar(255) NULL,
	pt money NULL,
	qt float NULL,
	ut int NULL,
	mt int NULL,
	montt money NULL,
	profit money NULL,
	nmr_fc nvarchar(50) NULL,
	nbrt int NULL,
	idref nvarchar(50) NULL,
	typ nvarchar(50) NULL,
	dat datetime NULL,
	rms float NULL,
	pv1 money NULL,
	pv2 money NULL,
	qtg float NULL,
	ug float NULL,
	lar float NULL,
	lan float NULL,
	compo nvarchar(255) NULL,
	uni float NULL,
	nom nvarchar(50) NULL,
	tim nvarchar(50) NULL,
	tim_e nvarchar(50) NULL,
	nom_e nvarchar(50) NULL,
	dat_e datetime NULL,
	
 CONSTRAINT tvent_PK PRIMARY KEY (idtv) 
)

CREATE TABLE typ(
	id int IDENTITY(1,1) NOT NULL,
	typ nvarchar(50) NULL,
 CONSTRAINT typ_PK PRIMARY KEY (id) 
)

CREATE TABLE typmark(
	ID int IDENTITY(1,1) NOT NULL,
	mark nvarchar(60) NULL,
	typ nvarchar(60) NULL,
 CONSTRAINT typmark_PK PRIMARY KEY (ID) 
)

CREATE TABLE TVehicle(
	id int IDENTITY(1,1) NOT NULL,
	Prop nvarchar(150) NULL,
	Matr nvarchar(150) NULL,
	Modele nvarchar(150) NULL,
	Dossier nvarchar(150) NULL,
	Ordre nvarchar(150) NULL,
	Sinisre nvarchar(150) NULL,
	Police nvarchar(150) NULL,
	nmr_f nvarchar(50) NULL,
 CONSTRAINT PK_TVehicle PRIMARY KEY (id)
)


