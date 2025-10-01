CREATE PROCEDURE [dbo].[spPosts_Detail]
    @PostId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT 
        p.Id,
        p.Title,
        p.Body,
        p.DateCreated,
        u.Username AS AuthorUsername
    FROM dbo.Posts p
    INNER JOIN dbo.Users u ON p.AuthorId = u.Id
    WHERE p.Id = @PostId;
END
GO
