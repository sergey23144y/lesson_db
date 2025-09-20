CREATE TABLE Users (
    ID SERIAL PRIMARY KEY,
    Username VARCHAR(50) UNIQUE NOT NULL,
    Password VARCHAR(100) NOT NULL,
    Email VARCHAR(100) UNIQUE NOT NULL,
    RegistrationDate DATE,
    Role VARCHAR(50) NOT NULL,
    Museum_ID INTEGER,
    FOREIGN KEY (Museum_ID) REFERENCES Museums(ID)
);

CREATE TABLE Exhibits (
    ID SERIAL PRIMARY KEY,
    Name VARCHAR(255) NOT NULL,
    Type_ID INTEGER,
    Author_ID INTEGER,
    Century_of_creation INTEGER,
    Year_of_acquisition INTEGER,
    Insurance_price NUMERIC,
    Museum_ID INTEGER,
    FOREIGN KEY (Type_ID) REFERENCES Exhibit_Types(ID),
    FOREIGN KEY (Author_ID) REFERENCES Authors(ID),
    FOREIGN KEY (Museum_ID) REFERENCES Museums(ID)
);


ALTER TABLE Exhibits ENABLE ROW LEVEL SECURITY;

CREATE OR REPLACE FUNCTION Exhibits_access_policy()
RETURNS boolean AS $$
BEGIN
  IF current_setting('app.current_user_role') = 'admin' THEN
    RETURN true;
  END IF;

  IF current_setting('app.current_user_role') = 'moderator' THEN
    RETURN (SELECT username FROM users WHERE username = current_setting('app.current_user') AND role = 'moderator') IS NOT NULL
           AND assigned_moderator = current_setting('app.current_user');
  END IF;

  -- Default deny access
  RETURN false;
END;
$$ LANGUAGE plpgsql;

CREATE POLICY Exhibits_policy
ON Exhibits
USING (Exhibits_access_policy());