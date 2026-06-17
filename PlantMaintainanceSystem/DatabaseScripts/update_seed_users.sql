-- ============================================================
--  PITS – Update / Insert test user credentials
--  Run this in SQL*Plus or SQL Developer against your Oracle 19c DB
--  when the USERS table already exists (EnsureCreated won't re-seed).
--
--  Passwords (ASP.NET Core PasswordHasher v3):
--    admin    →  Admin@123
--    reporter →  Reporter@123
--    engineer →  Engineer@123  (role = 'Engineer')
-- ============================================================

-- 1. Update admin password
UPDATE USERS
SET    PASSWORD_HASH = 'AQAAAAEAACcQAAAAEGPqyukd8kmF5BeFpK2dPkTxyWTh9CrCQw6UcsnTyBMEZl1mcbB1W8QbRnnN2LetDg=='
WHERE  USERNAME = 'admin';

-- 2. Update reporter password
UPDATE USERS
SET    PASSWORD_HASH = 'AQAAAAEAACcQAAAAEGBrVuqAOnaR2EI60rSH6yC7RBlHyJH7k9tig4f9CCLMoKzdEaox0MX0vgtkvRGqsw=='
WHERE  USERNAME = 'reporter';

-- 3. Update engineer: set known password + correct role to 'Engineer'
UPDATE USERS
SET    PASSWORD_HASH = 'AQAAAAEAACcQAAAAEJb1c5MWQKUXk0WIV5At73dnkd4dp9Fsw9RqlfkWqQZ/mLY8hkI5Rb3BN2T8G6NSEQ==',
       ROLE          = 'Engineer'
WHERE  USERNAME = 'engineer';

-- 4. If engineer row doesn't exist yet, insert it
--    (safe to run even if the UPDATE above already handled it)
MERGE INTO USERS u
USING (SELECT 3 AS USER_ID FROM DUAL) src
ON    (u.USER_ID = src.USER_ID)
WHEN NOT MATCHED THEN
    INSERT (USER_ID, USERNAME, PASSWORD_HASH, ROLE, EMAIL, FULL_NAME, DEPARTMENT, IS_ACTIVE, CREATED_AT)
    VALUES (
        3,
        'engineer',
        'AQAAAAEAACcQAAAAEJb1c5MWQKUXk0WIV5At73dnkd4dp9Fsw9RqlfkWqQZ/mLY8hkI5Rb3BN2T8G6NSEQ==',
        'Engineer',
        'engineer@iffco.local',
        'Maintenance Engineer',
        'Mechanical',
        1,
        TIMESTAMP '2026-06-01 00:00:00'
    );

COMMIT;

-- Verify
SELECT USER_ID, USERNAME, ROLE, IS_ACTIVE FROM USERS ORDER BY USER_ID;
