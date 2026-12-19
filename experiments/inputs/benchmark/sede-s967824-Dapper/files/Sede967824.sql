SELECT  c.PostId as PostId, c.UserId as C_UserId FROM 
  {{schema}}.Comments as c
  where c.PostId in (
    SELECT TOP 500 p2.Id from {{schema}}.Posts as p2
    where
    p2.Tags like '%android%' order by p2.CommentCount desc)
