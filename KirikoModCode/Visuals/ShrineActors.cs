using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace KirikoMod.KirikoModCode.Visuals;

public static class ShrineActors
{
    public const string Art = MainFile.ResPath + "/images/actors/";

    // Per-pose registration points are measured at the feet, not at the
    // sheet grid. The same pivot is used even when the silhouette extends.
    private readonly record struct Pose(int Left, int Top, int Right, int Bottom, int Pivot, int Floor);

    private static readonly Pose[] Courier =
    [
        new(124, 0, 336, 422, 230, 413), new(517, 0, 732, 422, 624, 413),
        new(905, 0, 1121, 422, 1014, 413), new(25, 423, 351, 828, 207, 819),
        new(420, 425, 821, 829, 602, 819), new(833, 465, 1245, 830, 1008, 819),
        new(113, 830, 343, 1254, 230, 1245), new(485, 831, 789, 1254, 612, 1245),
        new(884, 838, 1180, 1254, 1041, 1245)
    ];

    private static readonly Pose[] Fox =
    [
        new(12, 20, 386, 383, 222, 362), new(420, 13, 798, 383, 638, 362),
        new(836, 18, 1221, 383, 1056, 362), new(9, 447, 393, 802, 222, 780),
        new(414, 433, 804, 802, 638, 780), new(836, 430, 1238, 804, 1056, 780),
        new(12, 914, 412, 1204, 222, 1185), new(418, 872, 827, 1125, 600, 1185),
        new(833, 921, 1243, 1206, 1021, 1185)
    ];

    public static NCreatureVisuals Create(bool fox)
    {
        var root = new NCreatureVisuals { Name = fox ? "SpiritFox" : "ShrineCourier" };
        var size = fox ? new Vector2(226, 201) : new Vector2(165, 282);
        void Slot(Node node, string name)
        {
            node.Name = name;
            root.AddChild(node);
            node.Owner = root;
            node.UniqueNameInOwner = true;
        }

        Slot(new Control { MouseFilter = Control.MouseFilterEnum.Ignore }, "FormVfx");
        var body = new AnimatedSprite2D
        {
            SpriteFrames = Frames(fox),
            Centered = false,
            Offset = new Vector2(-260, -420),
            Scale = Vector2.One * (fox ? 0.60f : 0.68f),
            TextureFilter = CanvasItem.TextureFilterEnum.LinearWithMipmaps
        };
        Slot(body, "Visuals");
        Slot(new Control
        {
            Size = size, Position = new Vector2(-size.X / 2, -size.Y),
            MouseFilter = Control.MouseFilterEnum.Ignore
        }, "Bounds");
        Slot(new Marker2D { Position = new Vector2(0, -size.Y * 0.52f) }, "CenterPos");
        Slot(new Marker2D { Position = new Vector2(0, -size.Y - 24) }, "IntentPos");
        Slot(new Marker2D { Position = new Vector2(0, -size.Y - 16) }, "OrbPos");
        Slot(new Marker2D { Position = new Vector2(38, -size.Y + 25) }, "TalkPos");

        // The three relaxed poses in the source face left. Reflect the
        // sprite around its foot pivot without moving the hitbox or UI.
        if (!fox)
        {
            body.AnimationChanged += () =>
            {
                body.FlipH = body.Animation == "idle";
            };
        }
        body.AnimationFinished += () =>
        {
            if (body.Animation != "die") body.Play("idle");
        };
        body.Play("idle");
        body.FlipH = !fox;
        return root;
    }

    private static SpriteFrames Frames(bool fox)
    {
        var sheet = ResourceLoader.Load<Texture2D>(Art + (fox ? "fox.png" : "courier.png"));
        var tiles = (fox ? Fox : Courier).Select(p =>
        {
            var region = new Rect2(p.Left, p.Top, p.Right - p.Left, p.Bottom - p.Top);
            return new AtlasTexture
            {
                Atlas = sheet, Region = region, FilterClip = true,
                Margin = new Rect2(260 + p.Left - p.Pivot, 420 + p.Top - p.Floor,
                    520 - region.Size.X, 440 - region.Size.Y)
            };
        }).ToArray();

        var frames = new SpriteFrames();
        frames.RemoveAnimation("default");
        void Clip(string name, params (int index, int ms)[] poses)
        {
            frames.AddAnimation(name);
            frames.SetAnimationSpeed(name, 1000);
            frames.SetAnimationLoop(name, name == "idle");
            foreach (var (index, ms) in poses) frames.AddFrame(name, tiles[index], ms);
        }

        if (fox)
        {
            Clip("idle", (0, 840), (1, 520), (0, 630), (2, 130), (0, 680), (1, 520));
            Clip("gain", (1, 90), (3, 105), (4, 230), (3, 115), (1, 95));
            Clip("spend", (5, 65), (6, 95), (7, 140), (8, 95), (5, 125));
        }
        else
        {
            Clip("idle", (0, 720), (1, 640), (0, 520), (2, 110), (0, 570), (1, 610));
            Clip("attack", (3, 110), (4, 105), (5, 100), (3, 80));
            Clip("cast", (6, 150), (7, 240), (6, 90));
            Clip("power", (6, 240), (7, 340), (6, 120));
            Clip("hurt", (8, 160), (5, 110));
            Clip("die", (8, 175), (5, 400));
            Clip("revive", (5, 150), (6, 190));
        }
        return frames;
    }

    public static void Play(NCreatureVisuals root, string cue)
    {
        if (root.GetNodeOrNull<AnimatedSprite2D>("%Visuals") is not { } body ||
            !body.SpriteFrames.HasAnimation(cue)) return;
        body.Stop();
        body.Play(cue);
    }
}
