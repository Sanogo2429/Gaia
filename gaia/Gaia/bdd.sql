DROP DATABASE IF EXISTS SerreDB;
CREATE DATABASE SerreDB;
USE SerreDB;

CREATE TABLE Plante (
	 id INT PRIMARY KEY AUTO_INCREMENT,
	 nom Varchar(255),
	 Seuil_humidite  FLOAT Not null,
	Seuil_temperature  FLOAT Not null,
	Seuil_luminosite FLOAT Not null
);

INSERT INTO  Plante (nom, Seuil_humidite, Seuil_temperature, Seuil_luminosite) VALUES
('Lentille', 60, 22, 8000),
('Radis', 65, 17, 6000),
('Laitue', 70, 15, 5000),
('Épinard', 70, 14, 5000),
('Courgette', 65, 22, 8000),
('Haricot', 65, 21, 7000);

