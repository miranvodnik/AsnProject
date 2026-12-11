//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule object-or-collection-initializer
	//

	[DataContract]
	public class	object_or_collection_initializer : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule object-or-collection-initializer
		public enum production_kind : ushort	// enumerated production(s) of syntax rule object-or-collection-initializer
		{
			g_object_or_collection_initializer_1 = 1,	// object-initializer

			g_object_or_collection_initializer_2 = 2,	// collection-initializer

		};
		#endregion
		#region production markers associated with the syntax rule object-or-collection-initializer

		// markers associated with production: object-or-collection-initializer -> object-initializer

		public enum production_marker_1 : ushort
		{
			m_object_initializer,
			final
		};

		// markers associated with production: object-or-collection-initializer -> collection-initializer

		public enum production_marker_2 : ushort
		{
			m_collection_initializer,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule object-or-collection-initializer

		// Constructor declaration(s) associated with production(s) of syntax rule object-or-collection-initializer

		//
		// Constructor associated with the following production(s)
		// object-or-collection-initializer -> object-initializer

		//

		public object_or_collection_initializer (object_initializer p_object_initializer) : base ((uint) ProductionID._object_or_collection_initializer_ID, (uint) production_kind.g_object_or_collection_initializer_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_object_initializer = p_object_initializer;
		}

		//
		// Constructor associated with the following production(s)
		// object-or-collection-initializer -> collection-initializer

		//

		public object_or_collection_initializer (collection_initializer p_collection_initializer) : base ((uint) ProductionID._object_or_collection_initializer_ID, (uint) production_kind.g_object_or_collection_initializer_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_collection_initializer = p_collection_initializer;
		}

		public object_or_collection_initializer () { }

		// Copy constructor

		public object_or_collection_initializer (object_or_collection_initializer p_object_or_collection_initializer) : base (p_object_or_collection_initializer.id, p_object_or_collection_initializer.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_object_or_collection_initializer.appInfo;
			switch ((production_kind) p_object_or_collection_initializer.kind)
			{
				case production_kind.g_object_or_collection_initializer_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_object_initializer = (p_object_or_collection_initializer.m_object_initializer != null) ? new object_initializer (p_object_or_collection_initializer.m_object_initializer) : null) != null) m_object_initializer.parent = this;
					break;
				case production_kind.g_object_or_collection_initializer_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_collection_initializer = (p_object_or_collection_initializer.m_collection_initializer != null) ? new collection_initializer (p_object_or_collection_initializer.m_collection_initializer) : null) != null) m_collection_initializer.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "object_or_collection_initializer" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new object_or_collection_initializer (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_object_initializer?.Dispose ();
			m_collection_initializer?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule object-or-collection-initializer

		// Content changing function(s) associated with production(s) of syntax rule object-or-collection-initializer

		//
		// Content changing function associated with following production(s)
		// object-or-collection-initializer -> object-initializer

		//

		public void change(object_initializer p_object_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_object_or_collection_initializer_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_object_initializer = p_object_initializer;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// object-or-collection-initializer -> collection-initializer

		//

		public void change(collection_initializer p_collection_initializer)
		{
			_init ();
			this.kind = (uint) production_kind.g_object_or_collection_initializer_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_collection_initializer = p_collection_initializer;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule object-or-collection-initializer
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_object_initializer != null) && m_object_initializer.checkInclusion (element) ||
				(m_collection_initializer != null) && m_collection_initializer.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule object-or-collection-initializer

		//
		// emit production tree node associated with any production of syntax rule object-or-collection-initializer
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_object_or_collection_initializer_1:
					// emit syntax tree node associated with production
					// object-or-collection-initializer: object-initializer

					s += m_object_initializer.Emit (depth - 1);
				break;
				case production_kind.g_object_or_collection_initializer_2:
					// emit syntax tree node associated with production
					// object-or-collection-initializer: collection-initializer

					s += m_collection_initializer.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule object-or-collection-initializer
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "object_or_collection_initializer (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_object_or_collection_initializer_1:
					// emit syntax tree node associated with production
					// object-or-collection-initializer: object-initializer

					s += m_object_initializer.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_object_or_collection_initializer_2:
					// emit syntax tree node associated with production
					// object-or-collection-initializer: collection-initializer

					s += m_collection_initializer.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule object-or-collection-initializer

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule object-or-collection-initializer with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			object_or_collection_initializer.production_kind kind = (object_or_collection_initializer.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_1:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: object-initializer

						m_object_initializer.Visit (visitor, appData);
				break;
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_2:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: collection-initializer

						m_collection_initializer.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_object_initializer?.reparent (this);
			m_collection_initializer?.reparent (this);
		}

		//
		// initialize object associated with syntax rule object-or-collection-initializer
		//

		public void _init ()
		{
			m_object_initializer = null;
			m_collection_initializer = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule object-or-collection-initializer

		// counter of all nodes associated with syntax rule object-or-collection-initializer
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule object-or-collection-initializer
		[DataMember (Name = "m_object_initializer")] public object_initializer m_object_initializer { get; private set; }
		[DataMember (Name = "m_collection_initializer")] public collection_initializer m_collection_initializer { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule object-or-collection-initializer

		// delegate function (callback) prototype associated with syntax rule object-or-collection-initializer
		public delegate bool object_or_collection_initializer_Callback (SyntaxTreeCallbackReason reason, object_or_collection_initializer.production_kind kind, object_or_collection_initializer p_object_or_collection_initializer);

		// event associated with syntax rule object-or-collection-initializer
		public event object_or_collection_initializer_Callback object_or_collection_initializer_Event;

		// event trigger associated with syntax rule object-or-collection-initializer
		public bool Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason reason, object_or_collection_initializer.production_kind kind, object_or_collection_initializer p_object_or_collection_initializer)
		{
			bool? status = object_or_collection_initializer_Event?.Invoke (reason, kind, p_object_or_collection_initializer);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule object-or-collection-initializer
		//
		// traverse syntax tree node associated with any production of syntax rule object-or-collection-initializer
		//

		public void Traverse (object_or_collection_initializer p_object_or_collection_initializer)
		{
			if (p_object_or_collection_initializer.isLocked())
				return;
			p_object_or_collection_initializer.dolock();
			object_or_collection_initializer.production_kind kind = (object_or_collection_initializer.production_kind) p_object_or_collection_initializer.kind;
			p_object_or_collection_initializer.turn_reset ();
			if (Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_object_or_collection_initializer))
			switch (kind)
			{
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_1:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: object-initializer

					if (Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_or_collection_initializer))
						Traverse (p_object_or_collection_initializer.m_object_initializer);
					p_object_or_collection_initializer.turn_inc ();
					Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_or_collection_initializer);
				break;
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_2:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: collection-initializer

					if (Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_or_collection_initializer))
						Traverse (p_object_or_collection_initializer.m_collection_initializer);
					p_object_or_collection_initializer.turn_inc ();
					Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_object_or_collection_initializer);
				break;
			}
			Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_object_or_collection_initializer);
			p_object_or_collection_initializer.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule object-or-collection-initializer
		//

		public void TraverseCommon (object_or_collection_initializer p_object_or_collection_initializer)
		{
			object_or_collection_initializer.production_kind kind = (object_or_collection_initializer.production_kind) p_object_or_collection_initializer.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_object_or_collection_initializer))
			switch (kind)
			{
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_1:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: object-initializer

						TraverseCommon (p_object_or_collection_initializer.m_object_initializer);
				break;
				case object_or_collection_initializer.production_kind.g_object_or_collection_initializer_2:
					// traverse syntax tree node associated with production
					// object-or-collection-initializer: collection-initializer

						TraverseCommon (p_object_or_collection_initializer.m_collection_initializer);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_object_or_collection_initializer);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule object-or-collection-initializer

		//
		// create syntax tree node associated with production
		// object-or-collection-initializer: object-initializer

		//

		public object_or_collection_initializer object_or_collection_initializer_1 (object_initializer p_object_initializer)
		{
			object_or_collection_initializer p_object_or_collection_initializer_ref = new object_or_collection_initializer(p_object_initializer);
			p_object_initializer.parent = p_object_or_collection_initializer_ref;
			Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, object_or_collection_initializer.production_kind.g_object_or_collection_initializer_1, p_object_or_collection_initializer_ref);
			return p_object_or_collection_initializer_ref;
		}

		//
		// create syntax tree node associated with production
		// object-or-collection-initializer: collection-initializer

		//

		public object_or_collection_initializer object_or_collection_initializer_2 (collection_initializer p_collection_initializer)
		{
			object_or_collection_initializer p_object_or_collection_initializer_ref = new object_or_collection_initializer(p_collection_initializer);
			p_collection_initializer.parent = p_object_or_collection_initializer_ref;
			Raise_object_or_collection_initializer_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, object_or_collection_initializer.production_kind.g_object_or_collection_initializer_2, p_object_or_collection_initializer_ref);
			return p_object_or_collection_initializer_ref;
		}
		#endregion
	};
}
