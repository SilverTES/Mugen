using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Mugen.Animation;
using Mugen.Physics;
using Newtonsoft.Json.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;

namespace Mugen.Core
{
    public class Token
    {
        public static bool Exist(JObject jObject, string token)
        {
            return jObject.SelectToken(token) != null;
        }
        public static T? Get<T>(JObject jObject, string token)
        {
            var keyToken = jObject.SelectToken(token);

            if (keyToken != null)
                return jObject.SelectToken(token)!.Value<T>();

            return default;
        }
    }
    public class Field
    {
        /// <summary>
        /// Get Field by string name !
        /// </summary>
        /// <typeparam name="T">Class : Type</typeparam>
        /// <typeparam name="V">Value : Field</typeparam>
        /// <param name="name"> Name of the Field</param>
        /// <returns></returns>
        public static V? Get<T, V>(string name)
        {
            try
            {
                FieldInfo field = typeof(T).GetField(name)!;
                if (field != null)
                    return (V)field.GetValue(null)!;

            }
            catch (ArgumentNullException)
            {

            }

            return default;
        }
    }


    public static class Const
    {
        public const int NoIndex = -1;

    }
    public static class Enums
    {
        public static int Count<T>()
        {
            return Enum.GetNames(typeof(T)).Length;
        }
        public static int[] GetArray<T>()
        {
            return (int[])Enum.GetValues(typeof(T));
        }
        public static List<int> GetList<T>()
        {
            return [.. GetArray<T>()];
        }
    }

    public static class StaticType<T>
    {
        public static int _type = 0;
        public static string _name = "null";
    }
    public static class UID
    {
        static int _uniqueType = 0;
        private static readonly List<string> _types = ["null"];

        public static int Get<T>()
        {
            if (StaticType<T>._type != 0)
            {
                return StaticType<T>._type;
            }
            else
            {
                ++_uniqueType;
                StaticType<T>._type = _uniqueType;
                StaticType<T>._name = typeof(T).Name;
                _types.Add(StaticType<T>._name);
            }

            return StaticType<T>._type;
        }
        public static string Name<T>()
        {
            if (StaticType<T>._type != 0)
                return StaticType<T>._name;

            return "null";
        }
        public static string Name(int indexType)
        {
            if (indexType < 0 || indexType >= _types.Count)
                return "null";

            return _types[indexType];
        }

    }

    public static class FontService
    {
        private static byte[]? _fontData;
        private static Dictionary<int, SpriteFont> _cache = new Dictionary<int, SpriteFont>();
        private static GraphicsDevice? _device;

        public static void Initialize(GraphicsDevice device, string ttfPath)
        {
            _device = device;
            _fontData = File.ReadAllBytes(ttfPath);
        }
        public static void ClearFont()
        {
            _cache.Clear();
        }
        public static SpriteFont GetFont(int size)
        {
            if (!_cache.TryGetValue(size, out SpriteFont? value))
            {
                if (_fontData == null) return null!;

                using var ms = new MemoryStream(_fontData);
                // On ajoute LatinSupplement pour gérer les accents (é, à, ç, etc.)
                var ranges = new[] { SpriteFontPlus.CharacterRange.BasicLatin, SpriteFontPlus.CharacterRange.Latin1Supplement };

                var bakeResult = SpriteFontPlus.TtfFontBaker.Bake(ms, size, 1024, 1024, ranges);
                value = bakeResult.CreateSpriteFont(_device);
                _cache[size] = value;
            }
            return value;
        }
    }


    public class FontEX : IDisposable
    {
        private byte[]? _fontData;
        private Dictionary<int, SpriteFont> _cache = new Dictionary<int, SpriteFont>();
        private GraphicsDevice? _device;

        public void Initialize(GraphicsDevice device, string ttfPath)
        {
            _device = device;
            _fontData = File.ReadAllBytes(ttfPath);
        }
        public void ClearFont()
        {
            _cache.Clear();
        }
        public SpriteFont GetFont(int size)
        {
            if (!_cache.TryGetValue(size, out SpriteFont? value))
            {
                if (_fontData == null) return null!;

                using var ms = new MemoryStream(_fontData);
                // On ajoute LatinSupplement pour gérer les accents (é, à, ç, etc.)
                var ranges = new[] { SpriteFontPlus.CharacterRange.BasicLatin, SpriteFontPlus.CharacterRange.Latin1Supplement };

                var bakeResult = SpriteFontPlus.TtfFontBaker.Bake(ms, size, 1024, 1024, ranges);
                value = bakeResult.CreateSpriteFont(_device);
                _cache[size] = value;
            }
            return value;
        }

        public void Dispose()
        {
            ClearFont();
            _fontData = null;
            _device = null;
        }
    }


    public static class XML
    {
        public static string? GetAttributeValue(XmlNode xmlNode, string attribute)
        {
            return null != xmlNode.Attributes![attribute] ? xmlNode.Attributes[attribute]!.Value : "auto";
        }
        public static string SetAttributeValue(XmlNode xmlNode, string attribute, string value)
        {
            if (null != xmlNode.Attributes![attribute])
                xmlNode.Attributes[attribute]!.Value = value;

            return value;
        }
    }

    public static class FrameCounter
    {
        static float _deltaTime;

        static public long TotalFrames { get; private set; }
        static public float TotalSeconds { get; private set; }
        static public float AverageFramesPerSecond { get; private set; }
        static public float CurrentFramesPerSecond { get; private set; }

        public const int MAXIMUM_SAMPLES = 100;

        static private Queue<float> _sampleBuffer = new Queue<float>();

        static public string Fps()
        {
            return string.Format("{0}", Math.Round(AverageFramesPerSecond));
        }

        static public bool Update(GameTime gameTime)
        {
            _deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            CurrentFramesPerSecond = 1.0f / _deltaTime;

            _sampleBuffer.Enqueue(CurrentFramesPerSecond);

            if (_sampleBuffer.Count > MAXIMUM_SAMPLES)
            {
                _sampleBuffer.Dequeue();
                AverageFramesPerSecond = _sampleBuffer.Average(i => i);
            }
            else
            {
                AverageFramesPerSecond = CurrentFramesPerSecond;
            }

            TotalFrames++;
            TotalSeconds += _deltaTime;
            return true;
        }

        static public void Draw(SpriteBatch batch, SpriteFont font, Color color, float x = 1, float y = 1)
        {
            batch.DrawString(font, Fps(), new Vector2(x, y), color);
        }

    }

    public static class LimitFPS
    {
        static bool _limitFPS = false;

        public static void Toogle(Game game, GraphicsDeviceManager graphicsDeviceManager)
        {
            _limitFPS = !_limitFPS;

            game.IsFixedTimeStep = _limitFPS;
            graphicsDeviceManager.SynchronizeWithVerticalRetrace = _limitFPS;
            graphicsDeviceManager.ApplyChanges();

            Console.WriteLine("LimitFPS = " + _limitFPS);
        }
    }

    public class Shake
    {
        float _intensity;
        float _step;
        public bool IsShake { get; private set; }
        bool _shakeX;
        bool _shakeY;

        public void SetIntensity(float intensity, float step = 2, bool shakeX = true, bool shakeY = true)
        {
            _intensity = intensity;
            _step = step;
            IsShake = true;
            _shakeX = shakeX;
            _shakeY = shakeY;
        }

        public Vector2 GetVector2()
        {
            Vector2 vec = new Vector2();

            if (_intensity > 0)
            {
                IsShake = true;

                vec.X = _shakeX ? Misc.Rng.Next(-(int)_intensity, (int)_intensity) : 0;
                vec.Y = _shakeY ? Misc.Rng.Next(-(int)_intensity, (int)_intensity) : 0;

                _intensity -= _step;

            }
            else
            {
                IsShake = false;
            }

            return vec;
        }
    }

    public class EasingValue
    {
        public float Value { get; set; }
        Animate _animate = new();
        public EasingValue(float initValue = 0f)
        {
            Value = initValue;
            _animate.Add("easing");
        }
        public float SetValue(float newValue, Func<float, float, float, float, float> easing, float duration = 32f)
        {
            float prevValue = Value;
            //Value = newValue;
            

            _animate.SetMotion("easing", easing, new Tweening(prevValue, newValue, duration));
            _animate.Start("easing");

            return newValue;
        }

        public void Update(GameTime gameTime)
        {
            if (_animate.IsPlay())
            {
                Value = (int)_animate.Value();
            }

            _animate.NextFrame();
        }
    }
    public class EasingValue2D
    {
        public Vector2 Value { get; set; }
        AnimateVec2 _animate = new();
        public EasingValue2D(Vector2 initValue)
        {
            Value = initValue;
            _animate.Add("easing");
        }
        public Vector2 SetValue(Vector2 newValue, Func<float, float, float, float, float> easing, float duration = 32f)
        {
            Vector2 prevValue = Value;
            //Value = newValue;


            _animate.SetMotionVec2("easing", easing, new TweeningVec2(prevValue, newValue, duration));
            _animate.Start("easing");

            return newValue;
        }

        public void Update(GameTime gameTime)
        {
            if (_animate.IsPlay())
            {
                Value = _animate.Value();
            }

            _animate.NextFrame();
        }
    }

    public class Misc
    {
        public static string? ParentFolderName(string fullPathName) // Return the direct Parent only of a fullPath with fileName !
        {
            return Path.GetFileName(Path.GetDirectoryName(fullPathName));
        }

        public static Random Rng = new Random();

//        static public int Log(string message, int error = 0)
//        {
//#if DEBUG_ON
//                System.Console.Write(message);
//#endif
//            return error;
//        }

        public static void Log(string message, [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string? caller = null, [CallerFilePath] string? filePath = null)
        {
            string? fileName = filePath?.Split(@"\").Last();
            string name = fileName!.Split(".").First();

            Console.WriteLine($"{lineNumber} {name}.{caller}() : {message}");  
        }

        // Point in Range, Rect, Circle
        public static bool ValueInRange(int value, int mini, int maxi)
        {
            return value > mini && value < maxi;
        }
        public static bool ValueInRange(float value, float mini, float maxi)
        {
            return value > mini && value < maxi;
        }
        public static bool PointInRect(int x, int y, Rectangle rect)
        {
            return x > rect.X && x < rect.X + rect.Width &&
                    y > rect.Y && y < rect.Y + rect.Height;
        }
        public static bool PointInRect(float x, float y, RectangleF rect)
        {
            return x > rect.X && x < rect.X + rect.Width &&
                    y > rect.Y && y < rect.Y + rect.Height;
        }
        public static bool PointInRect(Point point, Rectangle rect)
        {
            return PointInRect(point.X, point.Y, rect);
        }
        public static bool PointInRect(Vector2 point, RectangleF rect)
        {
            return PointInRect(point.X, point.Y, rect);
        }
        public static bool CircleInCircle(int x, int y, int r, int x1, int y1, int r1)
        {
            int dx = x - x1;
            int dy = y - y1;
            int distance = (int)Math.Sqrt(dx * dx + dy * dy);

            if (distance < r + r1)
                return true;
            else
                return false;
        }
        public static bool CircleInCircle(float x, float y, float r, float x1, float y1, float r1)
        {
            float dx = x - x1;
            float dy = y - y1;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (distance < r + r1)
                return true;
            else
                return false;
        }
        // List utils
        public static void Swap<T>(IList<T> list, int indexA, int indexB)
        {
            T tmp = list[indexA];
            list[indexA] = list[indexB];
            list[indexB] = tmp;
        }
        public static void MoveToFront<T>(List<T> listNode, T element) where T : ZIndex
        {
            int index = element._index;

            for (int i = index; i < listNode.Count - 1; ++i)
            {
                Swap(listNode, i, i + 1);
            }

            listNode[listNode.Count - 1] = element;
        }
    }

    public class Array
    {
        public static bool IsExist<T>(List<T> list, int index)
        {
            if (index >= 0 && index < list.Count)
                if (null != list[index])
                    return true;

            return false;
        }
    }

    public class Grid2D<T>
    {
        T[] _grid;
        int _width;
        int _height;
        public int Width => _width;
        public int Height => _height;
        public T[] Grid => _grid;

        public Grid2D(int width, int height)
        {
            _width = width;
            _height = height;
            _grid = new T[width * height];
        }
        public int GetIndex(int x, int y)
        {
            return x + y * _width;
        }
        public bool IsInGrid(int x, int y)
        {
            return !(x < 0 || x > _width - 1 || y < 0 || y > _height - 1);
        }
        public T? Get(int x, int y)
        {
            if (!IsInGrid(x, y))
                return default;

            return _grid[GetIndex(x, y)];
        }
        public T Set(int x, int y, T value)
        {
            if (!IsInGrid(x, y))
                return default!;

            _grid[GetIndex(x, y)] = value;

            return value;
        }
        public void Fill(T value)
        {
            for (int x = 0; x < _width; x++)
            {
                for (int y = 0; y < _height; y++)
                {
                    Set(x, y, value);
                }
            }
        }
        public bool Resize(int width, int height, int destX = 0, int destY = 0)
        {
            if (width < 1 || height < 1)
                return false;

            T[] newGrid = new T[width * height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    newGrid[x + y * width] = Get(x - destX, y - destY)!;
                }
            }

            _grid = newGrid;

            _width = width;
            _height = height;

            return true;
        }

        public override string ToString()
        {
            string str = "\n";

            for (int row = 0; row < _height; row++)
            {
                for (int col = 0; col < _width; col++)
                {
                    str += $"{Get(col, row)}.";
                }
                str += "\n";
            }

            return str;
        }


    }

    [Obsolete]
    public class List2D<T> where T : new()
    {
        public int _width { get; private set; }
        public int _height { get; private set; }

        List<List<T>> _map2D = new List<List<T>>();

        public List2D(int width, int height)
        {
            _width = width;
            _height = height;

            //Console.WriteLine("--- Map2D will resized !");
            ResizeVecObject2D(_width, _height);
            //Console.WriteLine("--- Map2D is resized !");

        }

        public List<List<T>> Get2DList()
        {
            return _map2D;
        }
        public void ResizeVecObject2D(int width, int height)
        {
            _width = width;
            _height = height;

            //resizeVec<OBJECT>(_vecObject2D,_mapW);
            _map2D.Resize(_width, new List<T>());

            for (int i = 0; i < _map2D.Count; i++)
            {
                _map2D[i] = new List<T>();
            }

            for (int x = 0; x < _width; ++x)
            {
                //resizeVecPtr<OBJECT>(_vecObject2D[x], _mapH);
                _map2D[x].Resize(_height, new T());

                //ListExtra.Resize(_vecObject2D[x], _mapW);

                for (int y = 0; y < _height; ++y)
                {
                    _map2D[x][y] = new T();
                }
            }
        }
        public void KillAll()
        {
            for (int x = 0; x < _width; ++x)
            {
                for (int y = 0; y < _height; ++y)
                {
                    if (null != _map2D[x][y])
                    {
                        //std::cout << "delete at : " << x << " , " << y << " address = "<< _vecOject2D[x][y]<<  " \n";
                        //delete _vecObject2D[x][y];
                        _map2D[x][y] = default!;

                    }
                }
                _map2D[x].Clear();
            }
            _map2D.Clear();
        }
        public void FillObject2D(T cell)
        {
            for (int x = 0; x < _width; ++x)
            {
                for (int y = 0; y < _height; ++y)
                {
                    Put(x, y, cell);
                }
            }
        }
        public void FillObject2D<Type>() where Type : T, new()
        {
            for (int x = 0; x < _width; ++x)
            {
                for (int y = 0; y < _height; ++y)
                {
                    Type tile = new Type();
                    Put(x, y, tile);
                }
            }
        }
        public bool IsInMap(int x, int y)
        {
            if (x < 0 || x > _width - 1 ||
                y < 0 || y > _height - 1)
                return false;

            return true;
        }
        public bool IsInMap(Point point)
        {
            if (point.X < 0 || point.X > _width - 1 ||
                point.Y < 0 || point.Y > _height - 1)
                return false;

            return true;
        }
        public T? Get(int x, int y)
        {
            if (x < 0 || x > _width - 1 ||
                y < 0 || y > _height - 1)
                //return default(T);
                return default(T);
            else
                return _map2D[x][y];
        }
        public void Put(int x, int y, T cell)
        {
            if (x < 0 || x > _width - 1 ||
                y < 0 || y > _height - 1)
                return;
            //if (null != _map2D[x][y])
            _map2D[x][y] = cell;
        }

        public override string ToString()
        {
            return "[Width=" + _width + ":Height=" + _height + "]";
        }

    }
    public static class ListExtra
    {
        public static void Resize<T>(this List<T> list, int sz, T c)
        {
            if (null != list)
            {
                int cur = list.Count;
                if (sz < cur)
                    list.RemoveRange(sz, cur - sz);
                else if (sz > cur)
                {
                    if (sz > list.Capacity)//this bit is purely an optimisation, to avoid multiple automatic capacity changes.
                        list.Capacity = sz;
                    list.AddRange(Enumerable.Repeat(c, sz - cur));
                }
            }
            else
            {
                Console.WriteLine("Error >> ListExtra Resize : list is null !");
            }
        }
        public static void Resize<T>(this List<T> list, int sz) where T : class, new()
        {
            //Resize(list, sz, new T());
            list!.Resize(sz, default);
        }
    }
}
