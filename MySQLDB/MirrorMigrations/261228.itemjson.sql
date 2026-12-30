-- ============================================================================
-- 1. ESTRUCTURA DE TABLA ProductItem
-- (Si ya ejecutaste este ALTER TABLE en el paso anterior, borrá o comentá estas 3 líneas)
-- ============================================================================
ALTER TABLE `ProductItem`
  ADD COLUMN `SortOrder` INT NOT NULL DEFAULT 0 AFTER `Code`,
  ADD COLUMN `AssetsJson` JSON NULL AFTER `DocUrl`;

-- ============================================================================
-- 2. IDENTIFICAR EL PRODUCTO PADRE DE COACHING
-- IMPORTANTE: Verificá primero con:
--   SELECT Id, Code, PathUrl, Title FROM `Product`;
-- Si tu producto de coaching tiene otro Code o PathUrl, reemplazá el WHERE
-- o poné directamente el número: SET @coachingProductId = 5;
-- ============================================================================
SET @coachingProductId = (
  SELECT `Id`
  FROM `Product`
  WHERE `Code` = 'coaching' OR `PathUrl` LIKE '%coaching%'
  ORDER BY `Id` ASC
  LIMIT 1
);

-- Si querés asegurarte antes de insertar, verificá que @coachingProductId NO sea NULL.
START TRANSACTION;

-- ============================================================================
-- 3. CREAR LOS 10 PRODUCT ITEMS (idempotente: no duplica si ya existen por Code)
-- ============================================================================

-- 1) The Money Workshop
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'money-workshop-material', 10,
  'The Money Workshop',
  'Basic principles to do more with less. This material is designed to help you understand the fundamentals of financial management and growth.',
  NULL, NULL, NULL, NULL,
  '[{"id":"money-workshop-audio","type":"audio","label":"Workshop Audio","url":"https://gusaguiar.com/assets/bashar/money/Bashar - The Money Workshop Audio.MP3","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'money-workshop-material');

-- 2) Life Balance Assessment & Personal Vision Exercises
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'life-balance-assessment-material', 20,
  'Life Balance Assessment & Personal Vision Exercises',
  'A set of exercises designed to help you assess your current life balance and create a personal vision for your future. This material will guide you through self-reflection and goal-setting processes to align your actions with your values and aspirations.',
  NULL, 'https://gusaguiar.com/assets/coaching/Life Balance Assessment & Personal Vision Exercise.pdf', NULL, NULL,
  '[{"id":"life-balance-assessment-pdf","type":"pdf","label":"PDF Exercise","url":"https://gusaguiar.com/assets/coaching/Life Balance Assessment & Personal Vision Exercise.pdf","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'life-balance-assessment-material');

-- 3) Week One Commitment
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'week-one-commitment-material', 30,
  'Week One Commitment',
  'A commitment exercise designed to help you set clear intentions and take actionable steps towards your goals. This material will guide you through the process of defining your commitments for the week and tracking your progress.',
  NULL, 'https://gusaguiar.com/assets/coaching/mgottfried/Week One Commitment.pdf', NULL, NULL,
  '[{"id":"week-one-commitment-pdf","type":"pdf","label":"PDF Exercise","url":"https://gusaguiar.com/assets/coaching/mgottfried/Week One Commitment.pdf","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'week-one-commitment-material');

-- 4) A Refresher Course
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'refresher-course-material', 40,
  'A Refresher Course',
  'A refresher course designed to help you reinforce your understanding and skills. This material will guide you through the process of reviewing key concepts and applying them to real-world scenarios.',
  'https://dn721809.ca.archive.org/0/items/bashar-1-3-5-7-11-a-refresher-course-2020-07-18_202406/Bashar%20-%201-3-5-7-11%20-%20A%20Refresher%20Course%20%282020-07-18%29.ia.mp4', NULL, NULL, NULL,
  '[{"id":"refresher-course-video","type":"video","label":"Video Lesson","url":"https://dn721809.ca.archive.org/0/items/bashar-1-3-5-7-11-a-refresher-course-2020-07-18_202406/Bashar%20-%201-3-5-7-11%20-%20A%20Refresher%20Course%20%282020-07-18%29.ia.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'refresher-course-material');

-- 5) Bashar - Self Worth
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-self-worth-material', 50,
  'Bashar - Self Worth',
  'A course on building self-worth and confidence. This material will guide you through the process of understanding your value and developing a stronger sense of self.',
  'https://dn721609.ca.archive.org/0/items/bashar-self-worth-2016-11-05/Bashar%20-%20Self%20Worth%20%282016-11-05%29.ia.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-self-worth-video","type":"video","label":"Video Lesson","url":"https://dn721609.ca.archive.org/0/items/bashar-self-worth-2016-11-05/Bashar%20-%20Self%20Worth%20%282016-11-05%29.ia.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-self-worth-material');

-- 6) Bashar - 15 Minutes & Counting (Sample)
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-15-minutes-counting-material', 60,
  'Bashar - 15 Minutes & Counting (Sample)',
  'A video session exploring momentum, timing, and staying present while moving forward with clarity and focus.',
  'https://gusaguiar.com/assets/bashar/Bashar - 15 Minutos & Counting - Sample.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-15-minutes-counting-video","type":"video","label":"Video Sample","url":"https://gusaguiar.com/assets/bashar/Bashar - 15 Minutos & Counting - Sample.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-15-minutes-counting-material');

-- 7) Bashar - Brick Walls & Beliefs (Sample)
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-brick-walls-beliefs-material', 70,
  'Bashar - Brick Walls & Beliefs (Sample)',
  'A session focused on identifying limiting beliefs and understanding how mental barriers are constructed and dissolved.',
  'https://gusaguiar.com/assets/bashar/Bashar - Brick Walls & Beliefs - Sample.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-brick-walls-beliefs-video","type":"video","label":"Video Sample","url":"https://gusaguiar.com/assets/bashar/Bashar - Brick Walls & Beliefs - Sample.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-brick-walls-beliefs-material');

-- 8) Bashar - Going Gamma (Sample)
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-going-gamma-material', 80,
  'Bashar - Going Gamma (Sample)',
  'An exploration of heightened awareness and gamma brainwave states to support clarity, creativity, and insight.',
  'https://gusaguiar.com/assets/bashar/Bashar - Going Gamma - Sample.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-going-gamma-video","type":"video","label":"Video Sample","url":"https://gusaguiar.com/assets/bashar/Bashar - Going Gamma - Sample.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-going-gamma-material');

-- 9) Bashar - Nine Levels of Consciousness (Sample)
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-nine-levels-consciousness-material', 90,
  'Bashar - Nine Levels of Consciousness (Sample)',
  'A guided breakdown of the nine levels of consciousness and how each perspective shapes your daily experience.',
  'https://gusaguiar.com/assets/bashar/Bashar - Nine Levels of Consciousness - Sample.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-nine-levels-consciousness-video","type":"video","label":"Video Sample","url":"https://gusaguiar.com/assets/bashar/Bashar - Nine Levels of Consciousness - Sample.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-nine-levels-consciousness-material');

-- 10) Bashar - The Formula (Sample)
INSERT INTO `ProductItem` (`ProductId`, `PathUrl`, `Code`, `SortOrder`, `Title`, `Description`, `VideoUrl`, `PdfUrl`, `ImageUrl`, `DocUrl`, `AssetsJson`)
SELECT @coachingProductId, '', 'bashar-the-formula-material', 100,
  'Bashar - The Formula (Sample)',
  'An introduction to applying the core formula of following your highest excitement with integrity and zero insistence on outcome.',
  'https://gusaguiar.com/assets/bashar/Bashar - The Formula - Sample.mp4', NULL, NULL, NULL,
  '[{"id":"bashar-the-formula-video","type":"video","label":"Video Sample","url":"https://gusaguiar.com/assets/bashar/Bashar - The Formula - Sample.mp4","allowToUploadFile":true}]'
FROM DUAL
WHERE @coachingProductId IS NOT NULL
  AND NOT EXISTS (SELECT 1 FROM `ProductItem` WHERE `ProductId` = @coachingProductId AND `Code` = 'bashar-the-formula-material');

-- ============================================================================
-- 4. ASEGURAR ASIGNACIÓN DEL PRODUCTO PADRE (UserProduct) PARA LOS USUARIOS
-- ============================================================================
INSERT INTO `UserProduct` (`UserId`, `ProductId`)
SELECT u.`Id`, @coachingProductId
FROM `User` u
WHERE @coachingProductId IS NOT NULL
  AND u.`DeletedAt` IS NULL
  AND u.`Username` IN ('edgardogarcia', 'mgottfried', 'mgottfried1')
  AND NOT EXISTS (
    SELECT 1 FROM `UserProduct` up
    WHERE up.`UserId` = u.`Id` AND up.`ProductId` = @coachingProductId AND up.`DeletedAt` IS NULL
  );

-- ============================================================================
-- 5. ASIGNAR ÍTEMS A edgardogarcia (los 10 módulos)
-- ============================================================================
INSERT INTO `UserProductItem` (`UserId`, `ProductItemId`)
SELECT u.`Id`, pi.`Id`
FROM `User` u
JOIN `ProductItem` pi ON pi.`ProductId` = @coachingProductId
WHERE @coachingProductId IS NOT NULL
  AND u.`DeletedAt` IS NULL
  AND u.`Username` = 'edgardogarcia'
  AND pi.`Code` IN (
    'money-workshop-material',
    'life-balance-assessment-material',
    'week-one-commitment-material',
    'refresher-course-material',
    'bashar-self-worth-material',
    'bashar-15-minutes-counting-material',
    'bashar-brick-walls-beliefs-material',
    'bashar-going-gamma-material',
    'bashar-nine-levels-consciousness-material',
    'bashar-the-formula-material'
  )
  AND NOT EXISTS (
    SELECT 1 FROM `UserProductItem` upi
    WHERE upi.`UserId` = u.`Id` AND upi.`ProductItemId` = pi.`Id` AND upi.`DeletedAt` IS NULL
  );

-- ============================================================================
-- 6. ASIGNAR ÍTEMS A mgottfried y mgottfried1 (los 5 módulos)
-- ============================================================================
INSERT INTO `UserProductItem` (`UserId`, `ProductItemId`)
SELECT u.`Id`, pi.`Id`
FROM `User` u
JOIN `ProductItem` pi ON pi.`ProductId` = @coachingProductId
WHERE @coachingProductId IS NOT NULL
  AND u.`DeletedAt` IS NULL
  AND u.`Username` IN ('mgottfried', 'mgottfried1')
  AND pi.`Code` IN (
    'money-workshop-material',
    'life-balance-assessment-material',
    'week-one-commitment-material',
    'refresher-course-material',
    'bashar-self-worth-material'
  )
  AND NOT EXISTS (
    SELECT 1 FROM `UserProductItem` upi
    WHERE upi.`UserId` = u.`Id` AND upi.`ProductItemId` = pi.`Id` AND upi.`DeletedAt` IS NULL
  );

COMMIT;