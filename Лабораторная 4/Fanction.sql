
-- Симметричное внутреннее соединение с условием по внешнему ключу (Exhibits и Museums)
CREATE OR REPLACE FUNCTION get_exhibits_by_country(p_country_id INT)
RETURNS TABLE(exhibit_name VARCHAR, museum_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT e.Name AS exhibit_name, m.Name AS museum_name
    FROM Exhibits e
    JOIN Museums m ON e.Museum_ID = m.ID
    JOIN Cities c ON m.City_ID = c.ID
    WHERE c.Country_ID = p_country_id;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM get_exhibits_by_country(1);

-- Симметричное внутреннее соединение с условием по внешнему ключу (Exhibitions и Exhibition_Halls)
CREATE OR REPLACE FUNCTION get_exhibitions_by_hall_capacity(p_capacity INT)
RETURNS TABLE(exhibition_name VARCHAR, hall_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT ex.Name AS exhibition_name, eh.Name AS hall_name
    FROM Exhibitions ex
    JOIN Exhibition_Halls eh ON ex.Hall_ID = eh.ID
    WHERE eh.Capacity > p_capacity;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM get_exhibitions_by_hall_capacity(200);


-- Симметричное внутреннее соединение с условием по датам (Exhibitions и Cities)
CREATE OR REPLACE FUNCTION get_exhibitions_by_start_date(p_start_date DATE)
RETURNS TABLE(exhibition_name VARCHAR, city_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT ex.Name AS exhibition_name, c.Name AS city_name
    FROM Exhibitions ex
    JOIN Cities c ON ex.City_ID = c.ID
    WHERE ex.Start_date >= p_start_date;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM get_exhibitions_by_start_date('2023-01-01');


-- Симметричное внутреннее соединение с условием по датам (Authors и Exhibits)

CREATE OR REPLACE FUNCTION get_exhibits_by_author_birthdate(p_birthdate DATE)
RETURNS TABLE(author_name VARCHAR, exhibit_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT a.Full_name AS author_name, e.Name AS exhibit_name
    FROM Authors a
    JOIN Exhibits e ON a.ID = e.Author_ID
    WHERE a.Date_of_birth >= p_birthdate;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM get_exhibits_by_author_birthdate('1800-01-01');


--Симметричное внутреннее соединение без условия
-- Соединение Exhibits и Exhibit_Types

CREATE OR REPLACE FUNCTION get_exhibits_and_types()
RETURNS TABLE(exhibit_name VARCHAR, exhibit_type VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT e.Name AS exhibit_name, et.Name AS exhibit_type
    FROM Exhibits e
    JOIN Exhibit_Types et ON e.Type_ID = et.ID;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM get_exhibits_and_types();

--Соединение Exhibitions и Exhibition_Themes

CREATE OR REPLACE FUNCTION get_exhibitions_and_themes()
RETURNS TABLE(exhibition_name VARCHAR, theme_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT ex.Name AS exhibition_name, et.Name AS theme_name
    FROM Exhibitions ex
    JOIN Exhibition_Themes et ON ex.Theme_ID = et.ID;
END;
$$ LANGUAGE plpgsql;

 Select * from get_exhibitions_and_themes();

--Соединение Events и Exhibits
CREATE OR REPLACE FUNCTION get_events_and_exhibits()
RETURNS TABLE(event_id INT, exhibit_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT ev.ID AS event_id, ex.Name AS exhibit_name
    FROM Events ev
    JOIN Exhibits ex ON ev.Exhibit_ID = ex.ID;
END;
$$ LANGUAGE plpgsql;

Select * from get_events_and_exhibits();

--Левое внешнее соединение
CREATE OR REPLACE FUNCTION get_museums_and_exhibits()
RETURNS TABLE(museum_name VARCHAR, exhibit_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT m.Name AS museum_name, e.Name AS exhibit_name
    FROM Museums m
    LEFT JOIN Exhibits e ON m.ID = e.Museum_ID;
END;
$$ LANGUAGE plpgsql;

Select * from get_museums_and_exhibits();

--Правое внешнее соединение
CREATE OR REPLACE FUNCTION get_exhibits_and_museums()
RETURNS TABLE(exhibit_name VARCHAR, museum_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT e.Name AS exhibit_name, m.Name AS museum_name
    FROM Exhibits e
    RIGHT JOIN Museums m ON e.Museum_ID = m.ID;
END;
$$ LANGUAGE plpgsql;

Select * from  get_exhibits_and_museums();


--Запрос на запросе по принципу левого соединения

CREATE OR REPLACE FUNCTION get_exhibition_event_counts()
RETURNS TABLE(exhibition_name VARCHAR, number_of_events BIGINT) AS $$
BEGIN
    RETURN QUERY
    SELECT ex.Name AS exhibition_name, COUNT(ev.ID) AS number_of_events
    FROM Exhibitions ex
    LEFT JOIN Events ev ON ex.ID = ev.Exhibition_ID
    GROUP BY ex.Name;
END;
$$ LANGUAGE plpgsql;