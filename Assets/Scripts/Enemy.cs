using UnityEngine;

public enum EnemyKind
{
    Kobold,
    Rat,
    Bat,
    Goblin,
    Gnoll,
    Orc,
    Skeleton,
    Zombie,
    Imp,
    Ogre,
    Minotaur
}

public enum EnemyState
{
    Asleep,
    Wandering,
    Hunting,
    Fleeing
}

[System.Serializable]
public class Enemy
{
    public EnemyKind Kind;
    public string Name;
    public char Glyph;
    public int X;
    public int Y;
    public int Hp;
    public int MaxHp;
    public int Accuracy;
    public int Evasion;
    public int Armour;
    public int DamageSides;
    public int DamageBonus;
    public int Sight;
    public int NoticeRange;
    public int FleeHp;
    public int HomeX;
    public int HomeY;
    public int TargetX;
    public int TargetY;
    public bool HasTarget;
    public int Cooldown;
    public int FleeTime;
    public int Memory;
    public bool Broken;
    public int Slow;
    public int SlowTick;
    public bool Erratic;
    public EnemyState State;

    public bool Dead { get { return Hp <= 0; } }

    public static Enemy Create(EnemyKind kind, int x, int y)
    {
        Enemy e = new Enemy();
        e.Kind = kind;
        e.X = x;
        e.Y = y;
        e.HomeX = x;
        e.HomeY = y;
        e.TargetX = x;
        e.TargetY = y;
        e.State = Random.value < 0.3f ? EnemyState.Asleep : EnemyState.Wandering;
        e.Cooldown = Random.Range(1, 4);
        e.FleeHp = 1;
        e.Slow = 1;

        switch (kind)
        {
            case EnemyKind.Rat:
                e.Name = "rat";
                e.Glyph = 'r';
                e.MaxHp = e.Hp = 2;
                e.Accuracy = 2;
                e.Evasion = 5;
                e.DamageSides = 2;
                e.Sight = 6;
                e.NoticeRange = 3;
                break;

            case EnemyKind.Bat:
                e.Name = "bat";
                e.Glyph = 'b';
                e.MaxHp = e.Hp = 2;
                e.Accuracy = 2;
                e.Evasion = 6;
                e.DamageSides = 2;
                e.Sight = 8;
                e.NoticeRange = 5;
                e.Erratic = true;
                break;

            case EnemyKind.Goblin:
                e.Name = "goblin";
                e.Glyph = 'g';
                e.MaxHp = e.Hp = 4;
                e.Accuracy = 4;
                e.Evasion = 3;
                e.DamageSides = 5;
                e.Sight = 7;
                e.NoticeRange = 4;
                break;

            case EnemyKind.Gnoll:
                e.Name = "gnoll";
                e.Glyph = 'G';
                e.MaxHp = e.Hp = 6;
                e.Accuracy = 6;
                e.Evasion = 3;
                e.Armour = 1;
                e.DamageSides = 6;
                e.Sight = 7;
                e.NoticeRange = 4;
                break;

            case EnemyKind.Skeleton:
                e.Name = "skeleton";
                e.Glyph = 's';
                e.MaxHp = e.Hp = 5;
                e.Accuracy = 5;
                e.Evasion = 2;
                e.Armour = 2;
                e.DamageSides = 5;
                e.Sight = 7;
                e.NoticeRange = 4;
                e.FleeHp = 0;
                break;

            case EnemyKind.Zombie:
                e.Name = "zombie";
                e.Glyph = 'z';
                e.MaxHp = e.Hp = 8;
                e.Accuracy = 4;
                e.Evasion = 1;
                e.Armour = 1;
                e.DamageSides = 6;
                e.Sight = 6;
                e.NoticeRange = 3;
                e.FleeHp = 0;
                e.Slow = 2;
                break;

            case EnemyKind.Imp:
                e.Name = "imp";
                e.Glyph = 'i';
                e.MaxHp = e.Hp = 4;
                e.Accuracy = 6;
                e.Evasion = 5;
                e.Armour = 1;
                e.DamageSides = 6;
                e.Sight = 9;
                e.NoticeRange = 5;
                break;

            case EnemyKind.Orc:
                e.Name = "orc";
                e.Glyph = 'o';
                e.MaxHp = e.Hp = 7;
                e.Accuracy = 7;
                e.Evasion = 3;
                e.Armour = 2;
                e.DamageSides = 7;
                e.Sight = 7;
                e.NoticeRange = 4;
                e.FleeHp = 0;
                break;

            case EnemyKind.Ogre:
                e.Name = "ogre";
                e.Glyph = 'O';
                e.MaxHp = e.Hp = 13;
                e.Accuracy = 8;
                e.Evasion = 2;
                e.Armour = 3;
                e.DamageSides = 10;
                e.DamageBonus = 1;
                e.Sight = 7;
                e.NoticeRange = 4;
                e.FleeHp = 0;
                e.Slow = 2;
                break;

            case EnemyKind.Minotaur:
                e.Name = "minotaur";
                e.Glyph = 'M';
                e.MaxHp = e.Hp = 26;
                e.Accuracy = 8;
                e.Evasion = 3;
                e.Armour = 2;
                e.DamageSides = 8;
                e.DamageBonus = 1;
                e.Sight = 16;
                e.NoticeRange = 12;
                e.FleeHp = 0;
                e.State = EnemyState.Hunting;
                break;

            default:
                e.Name = "kobold";
                e.Glyph = 'k';
                e.MaxHp = e.Hp = 3;
                e.Accuracy = 3;
                e.Evasion = 3;
                e.DamageSides = 3;
                e.Sight = 7;
                e.NoticeRange = 4;
                break;
        }

        return e;
    }
}
