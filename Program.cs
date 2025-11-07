using HalloweenProject;

List<Sprite> sprites = new List<Sprite>();

sprites.Add(new Pumpkin());
sprites.Add(new Pumpkin());
sprites.Add(new Pumpkin());
sprites.Add(new Pumpkin());
sprites.Add(new Skeleton());
sprites.Add(new Bat());
sprites.Add(new Bat());

while (true)
{
    Console.CursorVisible = false;
    Console.Clear();

    foreach (Sprite sprite in sprites)
        sprite.Draw();

    Thread.Sleep(100);

    foreach (Sprite sprite in sprites)
        sprite.Move();
}
