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
	// class associated with syntax rule indexer-modifiers-optional
	//

	[DataContract]
	public class	indexer_modifiers_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule indexer-modifiers-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule indexer-modifiers-optional
		{
			g_indexer_modifiers_optional_1 = 1,	// %empty

			g_indexer_modifiers_optional_2 = 2,	// indexer-modifiers

		};
		#endregion
		#region production markers associated with the syntax rule indexer-modifiers-optional

		// markers associated with production: indexer-modifiers-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: indexer-modifiers-optional -> indexer-modifiers

		public enum production_marker_2 : ushort
		{
			m_indexer_modifiers,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule indexer-modifiers-optional

		// Constructor declaration(s) associated with production(s) of syntax rule indexer-modifiers-optional

		//
		// Constructor associated with the following production(s)
		// indexer-modifiers-optional -> %empty

		//

		public indexer_modifiers_optional () : base ((uint) ProductionID._indexer_modifiers_optional_ID, (uint) production_kind.g_indexer_modifiers_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// indexer-modifiers-optional -> indexer-modifiers

		//

		public indexer_modifiers_optional (indexer_modifiers p_indexer_modifiers) : base ((uint) ProductionID._indexer_modifiers_optional_ID, (uint) production_kind.g_indexer_modifiers_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_indexer_modifiers = p_indexer_modifiers;
		}

		// Copy constructor

		public indexer_modifiers_optional (indexer_modifiers_optional p_indexer_modifiers_optional) : base (p_indexer_modifiers_optional.id, p_indexer_modifiers_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_indexer_modifiers_optional.appInfo;
			switch ((production_kind) p_indexer_modifiers_optional.kind)
			{
				case production_kind.g_indexer_modifiers_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_indexer_modifiers_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_indexer_modifiers = (p_indexer_modifiers_optional.m_indexer_modifiers != null) ? new indexer_modifiers (p_indexer_modifiers_optional.m_indexer_modifiers) : null) != null) m_indexer_modifiers.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "indexer_modifiers_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new indexer_modifiers_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_indexer_modifiers?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule indexer-modifiers-optional

		// Content changing function(s) associated with production(s) of syntax rule indexer-modifiers-optional

		//
		// Content changing function associated with following production(s)
		// indexer-modifiers-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_modifiers_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// indexer-modifiers-optional -> indexer-modifiers

		//

		public void change(indexer_modifiers p_indexer_modifiers)
		{
			_init ();
			this.kind = (uint) production_kind.g_indexer_modifiers_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_indexer_modifiers = p_indexer_modifiers;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule indexer-modifiers-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_indexer_modifiers != null) && m_indexer_modifiers.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule indexer-modifiers-optional

		//
		// emit production tree node associated with any production of syntax rule indexer-modifiers-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_indexer_modifiers_optional_1:
					// emit syntax tree node associated with production
					// indexer-modifiers-optional: %empty

				break;
				case production_kind.g_indexer_modifiers_optional_2:
					// emit syntax tree node associated with production
					// indexer-modifiers-optional: indexer-modifiers

					s += m_indexer_modifiers.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule indexer-modifiers-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "indexer_modifiers_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_indexer_modifiers_optional_1:
					// emit syntax tree node associated with production
					// indexer-modifiers-optional: %empty

				break;
				case production_kind.g_indexer_modifiers_optional_2:
					// emit syntax tree node associated with production
					// indexer-modifiers-optional: indexer-modifiers

					s += m_indexer_modifiers.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule indexer-modifiers-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			indexer_modifiers_optional.production_kind kind = (indexer_modifiers_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: %empty

				break;
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: indexer-modifiers

						m_indexer_modifiers.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_indexer_modifiers?.reparent (this);
		}

		//
		// initialize object associated with syntax rule indexer-modifiers-optional
		//

		public void _init ()
		{
			m_indexer_modifiers = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule indexer-modifiers-optional

		// counter of all nodes associated with syntax rule indexer-modifiers-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule indexer-modifiers-optional
		[DataMember (Name = "m_indexer_modifiers")] public indexer_modifiers m_indexer_modifiers { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule indexer-modifiers-optional

		// delegate function (callback) prototype associated with syntax rule indexer-modifiers-optional
		public delegate bool indexer_modifiers_optional_Callback (SyntaxTreeCallbackReason reason, indexer_modifiers_optional.production_kind kind, indexer_modifiers_optional p_indexer_modifiers_optional);

		// event associated with syntax rule indexer-modifiers-optional
		public event indexer_modifiers_optional_Callback indexer_modifiers_optional_Event;

		// event trigger associated with syntax rule indexer-modifiers-optional
		public bool Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason reason, indexer_modifiers_optional.production_kind kind, indexer_modifiers_optional p_indexer_modifiers_optional)
		{
			bool? status = indexer_modifiers_optional_Event?.Invoke (reason, kind, p_indexer_modifiers_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule indexer-modifiers-optional
		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers-optional
		//

		public void Traverse (indexer_modifiers_optional p_indexer_modifiers_optional)
		{
			if (p_indexer_modifiers_optional.isLocked())
				return;
			p_indexer_modifiers_optional.dolock();
			indexer_modifiers_optional.production_kind kind = (indexer_modifiers_optional.production_kind) p_indexer_modifiers_optional.kind;
			p_indexer_modifiers_optional.turn_reset ();
			if (Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_indexer_modifiers_optional))
			switch (kind)
			{
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: %empty

				break;
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: indexer-modifiers

					if (Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_modifiers_optional))
						Traverse (p_indexer_modifiers_optional.m_indexer_modifiers);
					p_indexer_modifiers_optional.turn_inc ();
					Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_indexer_modifiers_optional);
				break;
			}
			Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_indexer_modifiers_optional);
			p_indexer_modifiers_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule indexer-modifiers-optional
		//

		public void TraverseCommon (indexer_modifiers_optional p_indexer_modifiers_optional)
		{
			indexer_modifiers_optional.production_kind kind = (indexer_modifiers_optional.production_kind) p_indexer_modifiers_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_indexer_modifiers_optional))
			switch (kind)
			{
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_1:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: %empty

				break;
				case indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_2:
					// traverse syntax tree node associated with production
					// indexer-modifiers-optional: indexer-modifiers

						TraverseCommon (p_indexer_modifiers_optional.m_indexer_modifiers);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_indexer_modifiers_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule indexer-modifiers-optional

		//
		// create syntax tree node associated with production
		// indexer-modifiers-optional: %empty

		//

		public indexer_modifiers_optional indexer_modifiers_optional_1 ()
		{
			indexer_modifiers_optional p_indexer_modifiers_optional_ref = new indexer_modifiers_optional();
			Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_1, p_indexer_modifiers_optional_ref);
			return p_indexer_modifiers_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// indexer-modifiers-optional: indexer-modifiers

		//

		public indexer_modifiers_optional indexer_modifiers_optional_2 (indexer_modifiers p_indexer_modifiers)
		{
			indexer_modifiers_optional p_indexer_modifiers_optional_ref = new indexer_modifiers_optional(p_indexer_modifiers);
			p_indexer_modifiers.parent = p_indexer_modifiers_optional_ref;
			Raise_indexer_modifiers_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, indexer_modifiers_optional.production_kind.g_indexer_modifiers_optional_2, p_indexer_modifiers_optional_ref);
			return p_indexer_modifiers_optional_ref;
		}
		#endregion
	};
}
