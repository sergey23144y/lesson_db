--BEGIN;

-- DO $$
-- DECLARE
-- 	sql_script TEXT;
-- BEGIN
-- 	sql_script := pg_read_file('E:\\Учеба\\Курс III\\Семестр VI\\ПСсСБД\\Лабораторная 3\\SqlDB.sql');
-- 	EXECUTE sql_script;
-- END $$;

INSERT INTO public.cities (name) VALUES ('Город1'), ('Город2'), ('Город3'); 
INSERT INTO public.urban_areas (name, id_city) VALUES ('Area1', 1), ('Area2', 2), ('Area3', 3); 
INSERT INTO public.types_of_ownership (name) VALUES ('Частная'), ('Не очень частная'); 
INSERT INTO public.atc (name, id_urban_area, id_type_of_ownership, year, phone) 
VALUES ('Name1', 1, 1, 2024, '794934444'),
('Name2', 2, 2, 2023, '794934442'),
('Name3', 2, 1, 2021, '794934443')
;

SELECT * FROM cities;
SELECT * FROM urban_areas;
SELECT * FROM atc;

--END;