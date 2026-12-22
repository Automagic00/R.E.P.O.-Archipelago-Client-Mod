using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace RepoAP
{
    // Ordering of locations is extremely important to maintain correct ID lookups

    class LocationNames
    {
        //Pelly Names
        static public readonly string standard_pelly = "Standard Pelly";
        static public readonly string glass_pelly = "Glass Pelly";
        static public readonly string gold_pelly = "Gold Pelly";
        
        //Shop Location Names
        static public readonly string upgrade_pur = "Upgrade Purchase";

        //Level Type Names
        static public readonly string swiftbroom_academy = "Swiftbroom Academy";
        static public readonly string headman_manor = "Headman Manor";
        static public readonly string mcjannek_station = "McJannek Station";
        static public readonly string museum_of_human_art = "Museum of Human Art";
        static public readonly string sunstone_valley_resort = "Sunstone Valley Resort";

        //---- Pellys ----
        static public readonly string swiftbroom_academy_standard_pelly = swiftbroom_academy + " " + standard_pelly;
        static public readonly string swiftbroom_academy_glass_pelly = swiftbroom_academy + " " + glass_pelly;
        static public readonly string swiftbroom_academy_gold_pelly = swiftbroom_academy + " " + gold_pelly;
        static public readonly string headman_mannor_standard_pelly = headman_manor + " " + standard_pelly;
        static public readonly string headman_mannor_glass_pelly = headman_manor + " " + glass_pelly;
        static public readonly string headman_mannor_gold_pelly = headman_manor + " " + gold_pelly;
        static public readonly string mcjannek_station_standard_pelly = mcjannek_station + " " + standard_pelly;
        static public readonly string mcjannek_station_glass_pelly = mcjannek_station + " " + glass_pelly;
        static public readonly string mcjannek_station_gold_pelly = mcjannek_station + " " + gold_pelly;
        static public readonly string museum_of_human_art_standard_pelly = museum_of_human_art + " " + standard_pelly;
        static public readonly string museum_of_human_art_glass_pelly = museum_of_human_art + " " + glass_pelly;
        static public readonly string museum_of_human_art_gold_pelly = museum_of_human_art + " " + gold_pelly;
        static public readonly string sunstone_valley_resort_standard_pelly = sunstone_valley_resort + " " + standard_pelly;
        static public readonly string sunstone_valley_resort_glass_pelly = sunstone_valley_resort + " " + glass_pelly;
        static public readonly string sunstone_valley_resort_gold_pelly = sunstone_valley_resort + " " + gold_pelly;

        //---- Valuables ----

        //-- Heaman Manor --
        static public readonly string goblet = "Goblet";
        static public readonly string uranium_mug = "Uranium Mug";
        static public readonly string emerald_bracelet = "Emerald Bracelet";
        static public readonly string ocarina = "Ocarina";
        static public readonly string pocket_watch = "Pocket Watch";
        static public readonly string music_box = "Music Box";
        static public readonly string instrument = "Instrument";
        static public readonly string doll = "Doll";
        static public readonly string uranium_plate = "Uranium Plate";
        static public readonly string globe = "Globe";
        static public readonly string frog = "Frog";
        static public readonly string toy_monkey = "Toy Monkey";
        static public readonly string money = "Money";
        static public readonly string small_vase = "Vase Small";
        static public readonly string radio = "Radio";
        static public readonly string gramophone = "Gramophone";
        static public readonly string ship_in_a_bottle = "Ship in a bottle";
        static public readonly string kettle = "Kettle";
        static public readonly string old_camera = "Old Camera";
        static public readonly string magnifying_glass = "Magnifying Glass";
        static public readonly string map = "Map";
        static public readonly string vase = "Vase";
        static public readonly string bottle = "Bottle";
        static public readonly string clown_doll = "Clown";
        static public readonly string trophy = "Trophy";
        static public readonly string television = "Television";
        static public readonly string diamond_display = "Diamond Display";
        static public readonly string scream_doll = "Scream Doll";
        static public readonly string telescope = "Telescope";
        static public readonly string chunky_vase = "Vase Chunky";
        static public readonly string big_vase = "Vase Big";
        static public readonly string piano = "Piano";
        static public readonly string animal_crate = "Animal Crate";
        static public readonly string harp = "Harp";
        static public readonly string painting = "Painting";
        static public readonly string grandfather_clock = "Grandfather Clock";
        static public readonly string dinosaur = "Dinosaur";
        static public readonly string golden_statue = "Golden Statue";
        static public readonly string coffin = "Coffin";

        //-- McJannek Station --
        static public readonly string keycard = "Keycard";
        static public readonly string uranium_petri_dish = "Uranium Petri Dish";
        static public readonly string eraser = "Eraser";
        static public readonly string pills = "Pills";
        static public readonly string stapler = "Stapler";
        static public readonly string usb_stick = "Usb stick";
        static public readonly string coffee_cup = "Coffee Cup";
        static public readonly string smartwatch = "Smartwatch";
        static public readonly string phone = "Phone";
        static public readonly string bonsai = "Bonsai";
        static public readonly string hdd = "HDD";
        static public readonly string calculator = "Calculator";
        static public readonly string vhs = "VHS";
        static public readonly string camera = "Camera";
        static public readonly string laptop = "Laptop";
        static public readonly string sample = "Sample";
        static public readonly string sample_pack = "Sample Six Pack";
        static public readonly string fan = "Fan";
        static public readonly string computer = "Computer";
        static public readonly string printer_3d = "3D Printer";
        static public readonly string propane_tank = "Propane Tank";
        static public readonly string scale = "Scale";
        static public readonly string flashlight = "Flashlight";
        static public readonly string fire_extinguisher = "Fire Extinguisher";
        static public readonly string icepick = "Icepick";
        static public readonly string barrel = "Barrel";
        static public readonly string sample_cooler = "Sample Cooler";
        static public readonly string big_sample = "Big Sample";
        static public readonly string creature_leg = "Creature Leg";
        static public readonly string guitar = "Guitar";
        static public readonly string ice_saw = "Ice Saw";
        static public readonly string flamethrower = "Flamethrower";
        static public readonly string ice_block = "Ice Block"; 
        static public readonly string snow_bike = "Snow Bike";
        static public readonly string centrifuge = "Centrifuge";
        static public readonly string sample_cooler_wide = "Sample Cooler Wide";
        static public readonly string science_station = "Science Station";
        static public readonly string heavy_water = "Heavy Water";
        static public readonly string jackhammer = "Jackhammer";
        static public readonly string server_rack = "Server Rack";
        static public readonly string cryo_pod = "Cryo Pod";

        //-- Swiftbroom Academy --
        static public readonly string eye_ball = "Eye Ball";
        static public readonly string diamond = "Diamond";
        static public readonly string bird_skull = "Bird Skull";
        static public readonly string bug = "Bug";
        static public readonly string glowing_jar = "Glowing Jar";
        static public readonly string small_gem = "Small Gem";
        static public readonly string small_potion = "Small Potion";
        static public readonly string chomp_book = "Chomp Book";
        static public readonly string love_potion = "Love Potion";
        static public readonly string red_mushroom = "Red Mushroom";
        static public readonly string pendant = "Pendant";
        static public readonly string fortune_card = "Fortune Card";
        static public readonly string levitation_potion = "Levitation Potion";
        static public readonly string gem_box = "Gem Box";
        static public readonly string crown = "Crown";
        static public readonly string power_crystal = "Power Crystal";
        static public readonly string time_glass = "Time Glass";
        static public readonly string goblin_head = "Goblin Head";
        static public readonly string tentacle = "Tentacle";
        static public readonly string star_wand = "Star Wand";
        static public readonly string poison_chalice = "Poison Chalice";
        static public readonly string crystal = "Crystal";
        static public readonly string crystal_ball = "Crystal Ball";
        static public readonly string eye_of_orpigox = "Eye of Orpigox";
        static public readonly string cube_of_knowledge = "Cube of Knowledge";
        static public readonly string master_potion = "Master Potion";
        static public readonly string unicorn_horn = "Unicorn Horn";
        static public readonly string forever_candle = "Forever Candle";
        static public readonly string cauldron_box = "Cauldron Box";
        static public readonly string spider_potion = "Spider Potion";
        static public readonly string griffin_statue = "Griffin Statue";
        static public readonly string dragon_skull = "Dragon Skull";
        static public readonly string alchemy_staion = "Alchemy Station";
        static public readonly string goblin_arm = "Goblin Arm";
        static public readonly string dumgolfs_staff = "Dumgolfs Staff";
        static public readonly string sword = "Sword";
        static public readonly string broom = "Broom";
        static public readonly string troll_finger = "Troll Finger";

        //-- Museum of Human Art --
        static public readonly string tooth = "Tooth";
        static public readonly string silverfish = "SilverFish";
        static public readonly string rubendoll = "RubenDoll";
        static public readonly string goldfish = "GoldFish";
        static public readonly string fish = "Fish";
        static public readonly string cool_brain = "Cool brain";
        static public readonly string toast = "Toast";
        static public readonly string goldtooth = "GoldTooth";
        static public readonly string wire_figure = "Wire Figure";
        static public readonly string flesh_blob = "Flesh Blob";
        static public readonly string banana_bow = "Banana Bow";
        static public readonly string cubic_tower = "Cubic Tower";
        static public readonly string car = "Car";
        static public readonly string ladybug = "ladybug";
        static public readonly string duck_man = "duck man";
        static public readonly string cube_ball = "Cube ball";
        static public readonly string cocktail = "Cocktail";
        static public readonly string pimpleguy = "PimpleGuy";
        static public readonly string plane = "Plane";
        static public readonly string pacifier = "Pacifier";
        static public readonly string monkeybox = "MonkeyBox";
        static public readonly string gumball = "Gumball";
        static public readonly string handface = "Handface";
        static public readonly string cubic_sculpture = "Cubic Sculpture";
        static public readonly string teeth_bot = "Teeth Bot";
        static public readonly string uranium_mug_deluxe = "Uranium Mug Deluxe";
        static public readonly string golden_swirl = "Golden Swirl";
        static public readonly string boombox = "Boombox";
        static public readonly string gem_burger = "Gem Burger";
        static public readonly string baby_head = "Baby Head";
        static public readonly string egg = "Egg";
        static public readonly string horse = "Horse";
        static public readonly string worm = "Worm";
        static public readonly string vinyl = "Vinyl";
        static public readonly string tray = "Tray";
        static public readonly string milk = "Milk";
        static public readonly string tall_guy = "Tall Guy";
        static public readonly string blender = "Blender";
        static public readonly string traffic_light = "Traffic Light";

        //- Sunstone Valley Resort
        static public readonly string golden_coin = "Golden Coin";
        static public readonly string golden_horse_shoe = "Golden Horse Shoe";
        static public readonly string golden_lock = "Golden lock";
        static public readonly string lighter = "Lighter";
        static public readonly string magnet = "Magnet";
        static public readonly string snow_globe = "Snow globe";
        static public readonly string mouth_harp = "Mouth Harp";
        static public readonly string fossil = "Fossil";
        static public readonly string gold_bar = "Gold Bar";
        static public readonly string horse_on_wheels = "Horse on wheels";
        static public readonly string lunch_box = "Lunch box";
        static public readonly string post_card = "Post card";
        static public readonly string sippy_cup = "Sippy cup";
        static public readonly string snake_in_a_can = "Snake in a can";
        static public readonly string harmonica = "Harmonica";
        static public readonly string pan_flute = "Pan Flute";
        static public readonly string backpack = "Backpack";
        static public readonly string cowboy_action_figure = "Cowboy action figure";
        static public readonly string cowboy_boot_trophy = "Cowboy boot trophy";
        static public readonly string fluffy_buddy = "Fluffy Buddy";
        static public readonly string mineral_case = "Mineral case";
        static public readonly string rattlesnake = "Rattlesnake";
        static public readonly string suitcase = "Suitcase";
        static public readonly string banjo = "Banjo";
        static public readonly string golden_shovel = "Golden Shovel";
        static public readonly string golden_wheel = "Golden Wheel";
        static public readonly string energy_crystal_chunk = "Energy Crystal Chunk";
        static public readonly string rocking_chair = "Rocking Chair";
        static public readonly string distillery = "Distillery";
        static public readonly string popcorn_stand = "Popcorn stand";
        static public readonly string golfcart = "Golfcart";
        static public readonly string shooting_cowboy = "Shooting Cowboy";
        static public readonly string bird_cage = "Bird Cage";
        static public readonly string explosive_tower = "Explosive Tower";
        static public readonly string zero_grav_crystal = "Zero Grav crystal";

        public static readonly ReadOnlyCollection<string> all_pelly_types = new ReadOnlyCollection<string>(new List<string>
        {
            standard_pelly,
            glass_pelly,
            gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_pellys_swiftbroom_academy = new ReadOnlyCollection<string>(new List<string>
        {
            swiftbroom_academy_standard_pelly,
            swiftbroom_academy_glass_pelly,
            swiftbroom_academy_gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_pellys_headman_manor = new ReadOnlyCollection<string>(new List<string>
        {
            headman_mannor_standard_pelly,
            headman_mannor_glass_pelly,
            headman_mannor_gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_pellys_mcjannek_station = new ReadOnlyCollection<string>(new List<string>
        {
            mcjannek_station_standard_pelly,
            mcjannek_station_glass_pelly,
            mcjannek_station_gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_pellys_museum_of_human_art = new ReadOnlyCollection<string>(new List<string>
        {
            museum_of_human_art_standard_pelly,
            museum_of_human_art_glass_pelly,
            museum_of_human_art_gold_pelly
        });

        public static readonly ReadOnlyCollection<string> all_pellys_sunstone_valley_resort = new ReadOnlyCollection<string>(new List<string>
        {
            sunstone_valley_resort_standard_pelly,
            sunstone_valley_resort_glass_pelly,
            sunstone_valley_resort_gold_pelly
        });

        // Order for levels is extremely important here to maintain location ID correctness
        public static readonly ReadOnlyCollection<string> all_pellys = new ReadOnlyCollection<string>(
            all_pellys_swiftbroom_academy
                .Concat(all_pellys_headman_manor)
                .Concat(all_pellys_mcjannek_station)
                .Concat(all_pellys_museum_of_human_art)
                .Concat(all_pellys_sunstone_valley_resort)
                .ToList()
        );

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
        static public readonly string animal_soul = "Animal Soul";
        static public readonly string apex_predator_soul = "Apex Predator Soul";
        static public readonly string bella_soul = "Bella Soul";
        static public readonly string birthday_boy_soul = "Birthday Boy Soul";
        static public readonly string bowtie_soul = "Bowtie Soul";
        static public readonly string chef_soul = "Chef Soul";
        static public readonly string cleanup_crew_soul = "Cleanup Crew Soul";
        static public readonly string clown_soul = "Clown Soul";
        static public readonly string elsa_soul = "Elsa Soul";
        static public readonly string gambit_soul = "Gambit Soul";
        static public readonly string headgrab_soul = "Headgrab Soul";
        static public readonly string headman_soul = "Headman Soul";
        static public readonly string heart_hugger_soul = "Heart Hugger Soul";
        static public readonly string hidden_soul = "Hidden Soul";
        static public readonly string huntsman_soul = "Huntsman Soul";
        static public readonly string loom_soul = "Loom Soul";
        static public readonly string mentalist_soul = "Mentalist Soul";
        static public readonly string oogly_soul = "Oogly Soul";
        static public readonly string peeper_soul = "Peeper Soul";
        static public readonly string reaper_soul = "Reaper Soul";
        static public readonly string robe_soul = "Robe Soul";
        static public readonly string rugrat_soul = "Rugrat Soul";
        static public readonly string shadow_child_soul = "Shadow Child Soul";
        static public readonly string spewer_soul = "Spewer Soul";
        static public readonly string tick_soul = "Tick Soul";      // only drops if the tick absorbs enough health from the player to reach 100hp
        static public readonly string trudge_soul = "Trudge Soul";
        static public readonly string upscream_soul = "Upscream Soul";
        static public readonly string pony_soul = "Pony Soul";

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
