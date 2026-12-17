using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace RepoAP
{
    class LocationNames
    {
        //Pelly Names
        static public string standard_pelly = "Standard Pelly";
        static public string glass_pelly = "Glass Pelly";
        static public string gold_pelly = "Gold Pelly";
        static public string[] pellys = [standard_pelly, glass_pelly, gold_pelly];

        //Shop Location Names
        static public string upgrade_pur = "Upgrade Purchase";

        //Level Type Names
        static public string swiftbroom_academy = "Swiftbroom Academy ";
        static public string headman_manor = "Headman Manor ";
        static public string mcjannek_station = "McJannek Station ";
        static public string museum_of_human_art = "Museum of Human Art ";
        static public string sunstone_valley_resort = "Sunstone Valley Resort ";

        //---- Valuables ----

        //-- Heaman Manor --
        public const string goblet = "Goblet";
        public const string uranium_mug = "Uranium Mug";
        public const string emerald_bracelet = "Emerald Bracelet";
        public const string ocarina = "Ocarina";
        public const string pocket_watch = "Pocket Watch";
        public const string music_box = "Music Box";
        public const string instrument = "Instrument";
        public const string doll = "Doll";
        public const string uranium_plate = "Uranium Plate";
        public const string globe = "Globe";
        public const string frog = "Frog";
        public const string toy_monkey = "Toy Monkey";
        public const string money = "Money";
        public const string small_vase = "Vase Small";
        public const string radio = "Radio";
        public const string gramophone = "Gramophone";
        public const string ship_in_a_bottle = "Ship in a bottle";
        public const string kettle = "Kettle";
        public const string old_camera = "Old Camera";
        public const string magnifying_glass = "Magnifying Glass";
        public const string map = "Map";
        public const string vase = "Vase";
        public const string bottle = "Bottle";
        public const string clown_doll = "Clown";
        public const string trophy = "Trophy";
        public const string television = "Television";
        public const string diamond_display = "Diamond Display";
        public const string scream_doll = "Scream Doll";
        public const string telescope = "Telescope";
        public const string chunky_vase = "Vase Chunky";
        public const string big_vase = "Vase Big";
        public const string piano = "Piano";
        public const string animal_crate = "Animal Crate";
        public const string harp = "Harp";
        public const string painting = "Painting";
        public const string grandfather_clock = "Grandfather Clock";
        public const string dinosaur = "Dinosaur";
        public const string golden_statue = "Golden Statue";
        public const string coffin = "Coffin";

        //-- McJannek Station --
        public const string keycard = "Keycard";
        public const string uranium_petri_dish = "Uranium Petri Dish";
        public const string eraser = "Eraser";
        public const string pills = "Pills";
        public const string stapler = "Stapler";
        public const string usb_stick = "Usb stick";
        public const string coffee_cup = "Coffee Cup";
        public const string smartwatch = "Smartwatch";
        public const string phone = "Phone";
        public const string bonsai = "Bonsai";
        public const string hdd = "HDD";
        public const string calculator = "Calculator";
        public const string vhs = "VHS";
        public const string camera = "Camera";
        public const string laptop = "Laptop";
        public const string sample = "Sample";
        public const string sample_pack = "Sample Six Pack";
        public const string fan = "Fan";
        public const string computer = "Computer";
        public const string printer_3d = "3D Printer";
        public const string propane_tank = "Propane Tank";
        public const string scale = "Scale";
        public const string flashlight = "Flashlight";
        public const string fire_extinguisher = "Fire Extinguisher";
        public const string icepick = "Icepick";
        public const string barrel = "Barrel";
        public const string sample_cooler = "Sample Cooler";
        public const string big_sample = "Big Sample";
        public const string creature_leg = "Creature Leg";
        public const string guitar = "Guitar";
        public const string ice_saw = "Ice Saw";
        public const string flamethrower = "Flamethrower";
        public const string ice_block = "Ice Block"; 
        public const string snow_bike = "Snow Bike";
        public const string centrifuge = "Centrifuge";
        public const string sample_cooler_wide = "Sample Cooler Wide";
        public const string science_station = "Science Station";
        public const string heavy_water = "Heavy Water";
        public const string jackhammer = "Jackhammer";
        public const string server_rack = "Server Rack";
        public const string cryo_pod = "Cryo Pod";

        //-- Swiftbroom Academy --
        public const string eye_ball = "Eye Ball";
        public const string diamond = "Diamond";
        public const string bird_skull = "Bird Skull";
        public const string bug = "Bug";
        public const string glowing_jar = "Glowing Jar";
        public const string small_gem = "Small Gem";
        public const string small_potion = "Small Potion";
        public const string chomp_book = "Chomp Book";
        public const string love_potion = "Love Potion";
        public const string red_mushroom = "Red Mushroom";
        public const string pendant = "Pendant";
        public const string fortune_card = "Fortune Card";
        public const string levitation_potion = "Levitation Potion";
        public const string gem_box = "Gem Box";
        public const string crown = "Crown";
        public const string power_crystal = "Power Crystal";
        public const string time_glass = "Time Glass";
        public const string goblin_head = "Goblin Head";
        public const string tentacle = "Tentacle";
        public const string star_wand = "Star Wand";
        public const string poison_chalice = "Poison Chalice";
        public const string crystal = "Crystal";
        public const string crystal_ball = "Crystal Ball";
        public const string eye_of_orpigox = "Eye of Orpigox";
        public const string cube_of_knowledge = "Cube of Knowledge";
        public const string master_potion = "Master Potion";
        public const string unicorn_horn = "Unicorn Horn";
        public const string forever_candle = "Forever Candle";
        public const string cauldron_box = "Cauldron Box";
        public const string spider_potion = "Spider Potion";
        public const string griffin_statue = "Griffin Statue";
        public const string dragon_skull = "Dragon Skull";
        public const string alchemy_staion = "Alchemy Station";
        public const string goblin_arm = "Goblin Arm";
        public const string dumgolfs_staff = "Dumgolfs Staff";
        public const string sword = "Sword";
        public const string broom = "Broom";
        public const string troll_finger = "Troll Finger";

        //-- Museum of Human Art --
        public const string tooth = "Tooth";
        public const string silverfish = "SilverFish";
        public const string rubendoll = "RubenDoll";
        public const string goldfish = "GoldFish";
        public const string fish = "Fish";
        public const string cool_brain = "Cool brain";
        public const string toast = "Toast";
        public const string goldtooth = "GoldTooth";
        public const string wire_figure = "Wire Figure";
        public const string flesh_blob = "Flesh Blob";
        public const string banana_bow = "Banana Bow";
        public const string cubic_tower = "Cubic Tower";
        public const string car = "Car";
        public const string ladybug = "ladybug";
        public const string duck_man = "duck man";
        public const string cube_ball = "Cube ball";
        public const string cocktail = "Cocktail";
        public const string pimpleguy = "PimpleGuy";
        public const string plane = "Plane";
        public const string pacifier = "Pacifier";
        public const string monkeybox = "MonkeyBox";
        public const string gumball = "Gumball";
        public const string handface = "Handface";
        public const string cubic_sculpture = "Cubic Sculpture";
        public const string teeth_bot = "Teeth Bot";
        public const string uranium_mug_deluxe = "Uranium Mug Deluxe";
        public const string golden_swirl = "Golden Swirl";
        public const string boombox = "Boombox";
        public const string gem_burger = "Gem Burger";
        public const string baby_head = "Baby Head";
        public const string egg = "Egg";
        public const string horse = "Horse";
        public const string worm = "Worm";
        public const string vinyl = "Vinyl";
        public const string tray = "Tray";
        public const string milk = "Milk";
        public const string tall_guy = "Tall Guy";
        public const string blender = "Blender";
        public const string traffic_light = "Traffic Light";

        //- Sunstone Valley Resort
        public const string golden_coin = "Golden Coin";
        public const string golden_horse_shoe = "Golden Horse Shoe";
        public const string golden_lock = "Golden lock";
        public const string lighter = "Lighter";
        public const string magnet = "Magnet";
        public const string snow_globe = "Snow globe";
        public const string mouth_harp = "Mouth Harp";
        public const string fossil = "Fossil";
        public const string gold_bar = "Gold Bar";
        public const string horse_on_wheels = "Horse on wheels";
        public const string lunch_box = "Lunch box";
        public const string post_card = "Post card";
        public const string sippy_cup = "Sippy cup";
        public const string snake_in_a_can = "Snake in a can";
        public const string harmonica = "Harmonica";
        public const string pan_flute = "Pan Flute";
        public const string backpack = "Backpack";
        public const string cowboy_action_figure = "Cowboy action figure";
        public const string cowboy_boot_trophy = "Cowboy boot trophy";
        public const string fluffy_buddy = "Fluffy Buddy";
        public const string mineral_case = "Mineral case";
        public const string rattlesnake = "Rattlesnake";
        public const string suitcase = "Suitcase";
        public const string banjo = "Banjo";
        public const string golden_shovel = "Golden Shovel";
        public const string golden_wheel = "Golden Wheel";
        public const string energy_crystal_chunk = "Energy Crystal Chunk";
        public const string rocking_chair = "Rocking Chair";
        public const string distillery = "Distillery";
        public const string popcorn_stand = "Popcorn stand";
        public const string golfcart = "Golfcart";
        public const string shooting_cowboy = "Shooting Cowboy";
        public const string bird_cage = "Bird Cage";
        public const string explosive_tower = "Explosive Tower";
        public const string zero_grav_crystal = "Zero Grav crystal";


        public static readonly ReadOnlyCollection<string> all_pellys = new ReadOnlyCollection<string>(new List<string>()
        {
           standard_pelly,
           glass_pelly,
           gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_levels_short = new ReadOnlyCollection<string>(new List<string>()
        {
           "Wizard",
           "Manor",
           "Arctic",
           "Museum",
           "Desert"
        });

        public static readonly ReadOnlyCollection<string> all_levels = new ReadOnlyCollection<string>(new List<string>
        {
            swiftbroom_academy,
            headman_manor,
            mcjannek_station,
            museum_of_human_art,
            sunstone_valley_resort
        });

        public static readonly ReadOnlyCollection<string> all_valuables_headman_manor = new ReadOnlyCollection<string>(new List<string>
        {
            goblet,
            uranium_mug,
            emerald_bracelet,
            ocarina,
            pocket_watch,
            music_box,
            instrument,
            doll,
            uranium_plate,
            globe,
            frog,
            toy_monkey,
            money,
            small_vase,
            radio,
            gramophone,
            ship_in_a_bottle,
            kettle,
            old_camera,
            magnifying_glass,
            map,
            vase,
            bottle,
            clown_doll,
            trophy,
            television,
            diamond_display,
            scream_doll,
            telescope,
            chunky_vase,
            big_vase,
            piano,
            animal_crate,
            harp,
            painting,
            grandfather_clock,
            dinosaur,
            golden_statue,
            coffin
        });

        public static readonly ReadOnlyCollection<string> all_valuables_mcjannek_station = new ReadOnlyCollection<string>(new List<string>
        {
            keycard,
            uranium_petri_dish,
            eraser,
            pills,
            stapler,
            usb_stick,
            coffee_cup,
            smartwatch,
            phone,
            bonsai,
            hdd,
            calculator,
            vhs,
            camera,
            laptop,
            sample,
            sample_pack,
            fan,
            computer,
            printer_3d,
            propane_tank,
            scale,
            flashlight,
            fire_extinguisher,
            icepick,
            barrel,
            sample_cooler,
            big_sample,
            creature_leg,
            guitar,
            ice_saw,
            flamethrower,
            ice_block,
            snow_bike,
            centrifuge,
            sample_cooler_wide,
            science_station,
            heavy_water,
            jackhammer,
            server_rack,
            cryo_pod
        });

        public static readonly ReadOnlyCollection<string> all_valuables_swiftbroom_academy = new ReadOnlyCollection<string>(new List<string>
        {
            eye_ball,
            diamond,
            bird_skull,
            bug,
            glowing_jar,
            small_gem,
            small_potion,
            chomp_book,
            love_potion,
            red_mushroom,
            pendant,
            fortune_card,
            levitation_potion,
            gem_box,
            crown,
            power_crystal,
            time_glass,
            goblin_head,
            tentacle,
            star_wand,
            poison_chalice,
            crystal,
            crystal_ball,
            eye_of_orpigox,
            cube_of_knowledge,
            master_potion,
            unicorn_horn,
            forever_candle,
            cauldron_box,
            spider_potion,
            griffin_statue,
            dragon_skull,
            alchemy_staion,
            goblin_arm,
            dumgolfs_staff,
            sword,
            broom,
            troll_finger
        });

        public static readonly ReadOnlyCollection<string> all_valuables_museum_of_human_art = new ReadOnlyCollection<string>(new List<string>
        {
            tooth,
            silverfish,
            rubendoll,
            goldfish,
            fish,
            cool_brain,
            toast,
            goldtooth,
            wire_figure,
            flesh_blob,
            banana_bow,
            cubic_tower,
            car,
            ladybug,
            duck_man,
            cube_ball,
            cocktail,
            pimpleguy,
            plane,
            pacifier,
            monkeybox,
            gumball,
            handface,
            cubic_sculpture,
            teeth_bot,
            uranium_mug_deluxe,
            golden_swirl,
            boombox,
            gem_burger,
            baby_head,
            egg,
            horse,
            worm,
            vinyl,
            tray,
            milk,
            tall_guy,
            blender,
            traffic_light
        });

        public static readonly ReadOnlyCollection<string> all_valuables_sunstone_valley_resort = new ReadOnlyCollection<string>(new List<string>
        {
            golden_coin,
            golden_horse_shoe,
            golden_lock,
            lighter,
            magnet,
            snow_globe,
            mouth_harp,
            fossil,
            gold_bar,
            horse_on_wheels,
            lunch_box,
            post_card,
            sippy_cup,
            snake_in_a_can,
            harmonica,
            pan_flute,
            backpack,
            cowboy_action_figure,
            cowboy_boot_trophy,
            fluffy_buddy,
            mineral_case,
            rattlesnake,
            suitcase,
            banjo,
            golden_shovel,
            golden_wheel,
            energy_crystal_chunk,
            rocking_chair,
            distillery,
            popcorn_stand,
            golfcart,
            shooting_cowboy,
            bird_cage,
            explosive_tower,
            zero_grav_crystal
        });

        public static readonly ReadOnlyCollection<string> all_valuables = new ReadOnlyCollection<string>(
                all_valuables_headman_manor
                .Concat(all_valuables_mcjannek_station)
                .Concat(all_valuables_swiftbroom_academy)
                .Concat(all_valuables_museum_of_human_art)
                .Concat(all_valuables_sunstone_valley_resort)
                .ToList()
        );

        // ---- Monster Souls ----
        public const string animal_soul = "Animal Soul";
        public const string apex_predator_soul = "Apex Predator Soul";
        public const string bella_soul = "Bella Soul";
        public const string birthday_boy_soul = "Birthday Boy Soul";
        public const string bowtie_soul = "Bowtie Soul";
        public const string chef_soul = "Chef Soul";
        public const string cleanup_crew_soul = "Cleanup Crew Soul";
        public const string clown_soul = "Clown Soul";
        public const string elsa_soul = "Elsa Soul";
        public const string gambit_soul = "Gambit Soul";
        public const string headgrab_soul = "Headgrab Soul";
        public const string headman_soul = "Headman Soul";
        public const string heart_hugger_soul = "Heart Hugger Soul";
        public const string hidden_soul = "Hidden Soul";
        public const string huntsman_soul = "Huntsman Soul";
        public const string loom_soul = "Loom Soul";
        public const string mentalist_soul = "Mentalist Soul";
        public const string oogly_soul = "Oogly Soul";
        public const string peeper_soul = "Peeper Soul";
        public const string reaper_soul = "Reaper Soul";
        public const string robe_soul = "Robe Soul";
        public const string rugrat_soul = "Rugrat Soul";
        public const string shadow_child_soul = "Shadow Child Soul";
        public const string spewer_soul = "Spewer Soul";
        public const string tick_soul = "Tick Soul";      // only drops if the tick absorbs enough health from the player to reach 100hp
        public const string trudge_soul = "Trudge Soul";
        public const string upscream_soul = "Upscream Soul";
        public const string pony_soul = "Pony Soul";

        public static readonly ReadOnlyCollection<string> all_monster_souls = new ReadOnlyCollection<string>(new List<string>
        {
            animal_soul,
            apex_predator_soul,
            bella_soul,
            birthday_boy_soul,
            bowtie_soul,
            chef_soul,
            cleanup_crew_soul,
            clown_soul,
            elsa_soul,
            gambit_soul,
            headgrab_soul,
            headman_soul,
            heart_hugger_soul,
            hidden_soul,
            huntsman_soul,
            loom_soul,
            mentalist_soul,
            oogly_soul,
            peeper_soul,
            reaper_soul,
            robe_soul,
            rugrat_soul,
            shadow_child_soul,
            spewer_soul,
            tick_soul,
            trudge_soul,
            upscream_soul,
            pony_soul
        });
    }
}
