--Итоговый запрос без условия

CREATE OR REPLACE FUNCTION total_exhibits()
RETURNS INTEGER AS $$
BEGIN
    RETURN (SELECT COUNT(*) FROM Exhibits);
END;
$$ LANGUAGE plpgsql;

SELECT total_exhibits();


--Итоговый запрос с условием на данные
CREATE OR REPLACE FUNCTION total_exhibits_since_19th_century()
RETURNS INTEGER AS $$
BEGIN
    RETURN (SELECT COUNT(*) FROM Exhibits WHERE Century_of_creation >= 19);
END;
$$ LANGUAGE plpgsql;

SELECT total_exhibits_since_19th_century();


--Итоговый запрос с условием на группы

CREATE OR REPLACE FUNCTION total_exhibits_by_museum()
RETURNS TABLE(returned_museum_id INTEGER, total_exhibits INTEGER) AS $$
BEGIN
    RETURN QUERY
    SELECT Museum_ID AS returned_museum_id, COUNT(*)::INTEGER AS total_exhibits
    FROM Exhibits
    GROUP BY Museum_ID;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM total_exhibits_by_museum();


--Итоговый запрос с условием на данные и на группы

CREATE OR REPLACE FUNCTION total_exhibits_by_museum_since_19th_century()
RETURNS TABLE(returned_museum_id INTEGER, total_exhibits INTEGER) AS $$
BEGIN
    RETURN QUERY
    SELECT Museum_ID AS returned_museum_id, COUNT(*)::INTEGER AS total_exhibits
    FROM Exhibits
    WHERE Century_of_creation >= 19
    GROUP BY Museum_ID;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM total_exhibits_by_museum_since_19th_century();

--Запрос на запросе по принципу итогового запроса

CREATE OR REPLACE FUNCTION exhibits_count_by_museum()
RETURNS TABLE(museum_name VARCHAR, total_exhibits INTEGER) AS $$
BEGIN
    RETURN QUERY
    WITH Exhibit_Counts AS (
        SELECT Museum_ID, COUNT(*)::INTEGER AS total_exhibits
        FROM Exhibits
        GROUP BY Museum_ID
    )
    SELECT mc.Name AS museum_name, ec.total_exhibits
    FROM Exhibit_Counts ec
    JOIN Museums mc ON ec.Museum_ID = mc.ID;
END;
$$ LANGUAGE plpgsql;

SELECT * FROM exhibits_count_by_museum();

--Запрос с подзапросом
CREATE OR REPLACE FUNCTION exhibits_above_avg_price()
RETURNS TABLE(exhibit_name VARCHAR, museum_name VARCHAR) AS $$
BEGIN
    RETURN QUERY
    SELECT e.Name, (SELECT Name FROM Museums WHERE ID = e.Museum_ID)
    FROM Exhibits e
    WHERE Insurance_price > (SELECT AVG(Insurance_price) FROM Exhibits);
END;
$$ LANGUAGE plpgsql;

SELECT * FROM exhibits_above_avg_price();