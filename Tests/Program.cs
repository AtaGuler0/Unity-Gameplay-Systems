using Gameplay;
using System;

int passed = 0;
void Check(bool ok, string name)
{
    if (!ok) throw new Exception(name);
    passed++;
}

var pool = new Pool<object>(() => new object());
var first = pool.Rent();
pool.Return(first);
bool rejected = false;
try { pool.Return(first); } catch (InvalidOperationException) { rejected = true; }
Check(rejected, "double return");
Check(ReferenceEquals(first, pool.Rent()), "reuse");

int[][] graph = { new[] { 1, 2 }, new[] { 0, 2 }, Array.Empty<int>() };
Check(Route.Distance(graph, 0, 2) == 1, "shortest route");
Check(Route.Distance(graph, 2, 1) == -1, "unreachable");
Check(Route.Distance(graph, 1, 1) == 0, "already there");

var grid = new TileMap(2, 2);
grid.Paint(1, 0, 3);
grid.Paint(1, 0, 3);
Check(grid.Undo() && grid[1, 0] == 0 && !grid.Undo(), "undo ignores unchanged tiles");

var jump = new Jump();
jump.Grounded(2);
Check(jump.TryJump(2.05, .1) && !jump.TryJump(2.06, .1), "consume jump");
jump.Grounded(3);
Check(!jump.TryJump(3.2, .1), "expired jump");

var peer = new Snapshot();
Check(peer.Apply(2, 5) && !peer.Apply(1, 9) && peer.X == 5, "stale snapshot");
var round = new Round();
int events = 0;
round.Changed += phase => events++;
Check(!round.Advance(Phase.Finished) && round.Advance(Phase.Playing) && events == 1, "phase event");
Check(round.Advance(Phase.Finished) && round.Advance(Phase.Waiting), "next round");

var audio = new SoundGate();
Check(audio.ShouldPlay(1,"hit") && !audio.ShouldPlay(1,"hit") && audio.ShouldPlay(2,"hit"), "audio gate");
Check(Progress.Migrate(new[]{"A","B"}, new[]{1,1,-1,2}).SetEquals(new[]{"B"}), "stable level IDs");
Console.WriteLine($"{passed} checks passed.");
