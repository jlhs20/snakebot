using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace snakebot;

public class Game1 : Game
{
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;
    private Texture2D _tileset;
    private Snake _snake;
    private Apple _apple;
    private KeyboardState _oldKeyboardState;
    private MathHelper.Random _random;
    private Cards _cards;
    private SpriteFont _font;
    private int _highScore = 0;
    private int _rewinds = 5;
    private int _state = 0;

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected override void Initialize()
    {
        _graphics.PreferredBackBufferWidth = 16*64;
        _graphics.PreferredBackBufferHeight = 13*64;
        _graphics.PreferMultiSampling = true;
        _graphics.GraphicsProfile = GraphicsProfile.HiDef;
        _graphics.ApplyChanges();

        GraphicsDevice.RasterizerState = RasterizerState.CullNone;

        _snake = new Snake(null);
        _random = new MathHelper.Random();
        _apple = new Apple((3, 3));
        RandomizeApple();
        _cards = new Cards(_snake);

        _rewinds = 5;

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _tileset = Content.Load<Texture2D>("grasstiles");
        _font = Content.Load<SpriteFont>("Arial");
        _snake.LoadContent(Content);
        _apple.LoadContent(Content);
        _cards.LoadContent(Content);
    }

    private void RandomizeApple()
    {
        List<(int, int)> tiles = new();
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 9; y++)
            {
                if (!_snake.Segments.Contains<(int, int)>((x, y)))
                    tiles.Add((x, y));
            }
        }
        _apple.Position = tiles[_random.Next(0, tiles.Count)];
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        if (_apple.Position == _snake.Segments[0])
        {
            _snake.Grow();
            RandomizeApple();
            if (_snake.Segments.Length - 6 > _highScore) _highScore = _snake.Segments.Length - 6;
        }

        if (_snake.Segments[0].Item1 > 15 || _snake.Segments[0].Item1 < 0 || _snake.Segments[0].Item2 < 0 || _snake.Segments[0].Item2 > 8 || _snake.Segments[1..].Contains(_snake.Segments[0]))
        {
            _snake.Dead = true;
        }

        KeyboardState keyboardState = Keyboard.GetState();
        if (_state == 0 && keyboardState.IsKeyDown(Keys.Enter) && !_oldKeyboardState.IsKeyDown(Keys.Space)) _state = 1;
        if (_snake.Dead && keyboardState.IsKeyDown(Keys.Enter) && !_oldKeyboardState.IsKeyDown(Keys.Enter)) Initialize();
        if (_snake.Dead && keyboardState.IsKeyDown(Keys.R) && !_oldKeyboardState.IsKeyDown(Keys.Enter) && _rewinds > 0)
        {
            _snake.Rewind();
            _snake.Rewind();
            _snake.Rewind();
            _snake.Rewind();
            _snake.Rewind();
            _rewinds--;
            _snake.Dead = false;
            _cards.CancelRun();
            _cards.Rerolls++;
        }
        // if (keyboardState.IsKeyDown(Keys.F) && !_oldKeyboardState.IsKeyDown(Keys.F)) _snake.Flip();
        // if (keyboardState.IsKeyDown(Keys.R) && !_oldKeyboardState.IsKeyDown(Keys.R)) _snake.Rewind(); // we want to only allow this on death, and to only allow so many rewinds
        _oldKeyboardState = keyboardState;

        if (_snake.Segments.Length == 16*9) _state = 2; // board is full

        if (_state == 1)
        {
            _snake.Update(gameTime);
            _apple.Update(gameTime);
            _cards.Update(gameTime);
        }

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _spriteBatch.Begin();

        
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 9; y++)
            {
                _spriteBatch.Draw(_tileset, new Rectangle(x*64, y*64, 64, 64), new Rectangle(((x+y*16)%7)*64, 0, 64, 64), (x+y)%2 == 0 ? Color.White : Color.LightGray);
            }
        }
        _snake.Draw(gameTime, _spriteBatch, GraphicsDevice);
        _apple.Draw(gameTime, _spriteBatch);
        if (!_snake.Dead) _cards.Draw(gameTime, _spriteBatch);

        
        if (_state == 0)
        {
            Vector2 measureTitle = _font.MeasureString("Snakebot");
            _spriteBatch.DrawString(_font, "Snakebot", new Vector2(8*64, 64) - measureTitle/2, Color.White);
            _spriteBatch.DrawString(_font, "Eat apples by giving your snake instructions.\nOnly the first five cards are executed.\nArrange these cards using arrow keys.\nExecute instructions with ENTER.", new Vector2(16, 64*9), Color.White);
        }
        else if (_snake.Dead)
        {
            Vector2 measureTitle = _font.MeasureString("You Died!");
            _spriteBatch.DrawString(_font, "You Died!", new Vector2(8*64, 64) - measureTitle/2, Color.White);
            _spriteBatch.DrawString(_font, $"Press R to rewind ({_rewinds} left)\nPress ENTER to restart", new Vector2(16, 64*10), Color.White);
        }
        else if (_state == 2)
        {
            Vector2 measureTitle = _font.MeasureString("You Win!");
            _spriteBatch.DrawString(_font, "You Win!", new Vector2(8*64, 64) - measureTitle/2, Color.White);
        }

        _spriteBatch.DrawString(_font, $"Score: {_snake.Segments.Length - 6}", new Vector2(0, 64*12 + 12), Color.White);
        _spriteBatch.DrawString(_font, $"High: {_highScore}", new Vector2(64*16/3, 64*12 + 12), Color.White);
        _spriteBatch.DrawString(_font, $"(R)erolls: {_cards.Rerolls}", new Vector2(64*16/3*2, 64*12 + 12), Color.White);
        _spriteBatch.End();

        base.Draw(gameTime);
    }
}
