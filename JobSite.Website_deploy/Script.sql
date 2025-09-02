
CREATE PROCEDURE GetJobCountByCategory
	@JobCategory INT
AS
BEGIN
	SET NOCOUNT ON;

    SELECT COUNT(JobNo) FROM vwJobsLIVE WHERE (JobCatID = @JobCategory  OR @JobCategory = 0)
	
	SET NOCOUNT OFF;
END
GO
