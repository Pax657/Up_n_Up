using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

namespace UpNUp;

public sealed class SoundManager
{
    Sound music;
    Sound jump;
    Sound hitEnemy;
    Sound killEnemy;
    Sound death;

    private static readonly Lazy<SoundManager> instance =
        new Lazy<SoundManager>(() => new SoundManager());

    public static  SoundManager Instance => instance.Value;
    private SoundManager()
    {
        Raylib.InitAudioDevice();

        music = Raylib.LoadSound("assets/music.mp3");
        jump = Raylib.LoadSound("assets/jump.mp3");
        hitEnemy = Raylib.LoadSound("assets/punchEnemy.mp3");
        killEnemy = Raylib.LoadSound("assets/killEnemy.mp3");
        death = Raylib.LoadSound("assets/death.mp3");

    }

    public void playMusic()
    {
        //Raylib.PlaySound(music);
    }

    public void playJump()
    {
        Raylib.PlaySound(jump);
    }

    public void playHitEnemy()
    {
        Raylib.PlaySound(hitEnemy);
    }
    public void playKillEnemy()
    {
        Raylib.PlaySound(killEnemy);
    }
    public void playDeath()
    {
        Raylib.PlaySound(death);
    }

}

