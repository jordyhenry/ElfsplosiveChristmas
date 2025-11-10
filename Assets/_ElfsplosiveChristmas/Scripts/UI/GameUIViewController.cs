using System;
using System.Collections.Generic;
using ElfsplosiveChristmas.Domain;
using ElfsplosiveChristmas.Spawner;

namespace ElfsplosiveChristmas.UI
{
    public class GameUIViewController
    {
        private GameUIView _view;
        public GameUIViewController(GameUIView view)
        {
            _view = view;
        }

        public void ShowView(List<Tuple<UIColorScheme, ElfSpawner>> elfSpawnersWithColor) =>
            _view.Setup(elfSpawnersWithColor);
    }
}
