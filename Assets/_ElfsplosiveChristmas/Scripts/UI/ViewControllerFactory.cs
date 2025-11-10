using UnityEngine;

namespace ElfsplosiveChristmas.UI
{
    public class ViewControllerFactory
    {
        private ViewCollection _viewCollection;

        public ViewControllerFactory(ViewCollection viewCollection)
        {
            _viewCollection = viewCollection;
        }
        
        public GameUIViewController CreateGameUIViewController()
        {
            var gameUI = Object.Instantiate(_viewCollection.GameUIView);
            return new GameUIViewController(gameUI);
        }
    }
}