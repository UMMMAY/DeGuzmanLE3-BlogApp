CREATE PROCEDURE [dbo].[spPosts_List]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.Id,
        p.Title,
        u.Username AS AuthorUsername,
        p.DateCreated,
        LEFT(p.Body, 20) AS Preview
    FROM dbo.Posts p
    INNER JOIN dbo.Users u ON p.AuthorId = u.Id
    ORDER BY p.DateCreated DESC;
END
GO
