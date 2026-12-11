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
	// class associated with syntax rule for-iterator-optional
	//

	[DataContract]
	public class	for_iterator_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule for-iterator-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule for-iterator-optional
		{
			g_for_iterator_optional_1 = 1,	// %empty

			g_for_iterator_optional_2 = 2,	// for-iterator

		};
		#endregion
		#region production markers associated with the syntax rule for-iterator-optional

		// markers associated with production: for-iterator-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: for-iterator-optional -> for-iterator

		public enum production_marker_2 : ushort
		{
			m_for_iterator,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule for-iterator-optional

		// Constructor declaration(s) associated with production(s) of syntax rule for-iterator-optional

		//
		// Constructor associated with the following production(s)
		// for-iterator-optional -> %empty

		//

		public for_iterator_optional () : base ((uint) ProductionID._for_iterator_optional_ID, (uint) production_kind.g_for_iterator_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// for-iterator-optional -> for-iterator

		//

		public for_iterator_optional (for_iterator p_for_iterator) : base ((uint) ProductionID._for_iterator_optional_ID, (uint) production_kind.g_for_iterator_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_for_iterator = p_for_iterator;
		}

		// Copy constructor

		public for_iterator_optional (for_iterator_optional p_for_iterator_optional) : base (p_for_iterator_optional.id, p_for_iterator_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_for_iterator_optional.appInfo;
			switch ((production_kind) p_for_iterator_optional.kind)
			{
				case production_kind.g_for_iterator_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_for_iterator_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_for_iterator = (p_for_iterator_optional.m_for_iterator != null) ? new for_iterator (p_for_iterator_optional.m_for_iterator) : null) != null) m_for_iterator.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "for_iterator_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new for_iterator_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_for_iterator?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule for-iterator-optional

		// Content changing function(s) associated with production(s) of syntax rule for-iterator-optional

		//
		// Content changing function associated with following production(s)
		// for-iterator-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_for_iterator_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// for-iterator-optional -> for-iterator

		//

		public void change(for_iterator p_for_iterator)
		{
			_init ();
			this.kind = (uint) production_kind.g_for_iterator_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_for_iterator = p_for_iterator;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule for-iterator-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_for_iterator != null) && m_for_iterator.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule for-iterator-optional

		//
		// emit production tree node associated with any production of syntax rule for-iterator-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_for_iterator_optional_1:
					// emit syntax tree node associated with production
					// for-iterator-optional: %empty

				break;
				case production_kind.g_for_iterator_optional_2:
					// emit syntax tree node associated with production
					// for-iterator-optional: for-iterator

					s += m_for_iterator.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule for-iterator-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "for_iterator_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_for_iterator_optional_1:
					// emit syntax tree node associated with production
					// for-iterator-optional: %empty

				break;
				case production_kind.g_for_iterator_optional_2:
					// emit syntax tree node associated with production
					// for-iterator-optional: for-iterator

					s += m_for_iterator.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule for-iterator-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			for_iterator_optional.production_kind kind = (for_iterator_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case for_iterator_optional.production_kind.g_for_iterator_optional_1:
					// traverse syntax tree node associated with production
					// for-iterator-optional: %empty

				break;
				case for_iterator_optional.production_kind.g_for_iterator_optional_2:
					// traverse syntax tree node associated with production
					// for-iterator-optional: for-iterator

						m_for_iterator.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_for_iterator?.reparent (this);
		}

		//
		// initialize object associated with syntax rule for-iterator-optional
		//

		public void _init ()
		{
			m_for_iterator = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule for-iterator-optional

		// counter of all nodes associated with syntax rule for-iterator-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule for-iterator-optional
		[DataMember (Name = "m_for_iterator")] public for_iterator m_for_iterator { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule for-iterator-optional

		// delegate function (callback) prototype associated with syntax rule for-iterator-optional
		public delegate bool for_iterator_optional_Callback (SyntaxTreeCallbackReason reason, for_iterator_optional.production_kind kind, for_iterator_optional p_for_iterator_optional);

		// event associated with syntax rule for-iterator-optional
		public event for_iterator_optional_Callback for_iterator_optional_Event;

		// event trigger associated with syntax rule for-iterator-optional
		public bool Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason reason, for_iterator_optional.production_kind kind, for_iterator_optional p_for_iterator_optional)
		{
			bool? status = for_iterator_optional_Event?.Invoke (reason, kind, p_for_iterator_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule for-iterator-optional
		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator-optional
		//

		public void Traverse (for_iterator_optional p_for_iterator_optional)
		{
			if (p_for_iterator_optional.isLocked())
				return;
			p_for_iterator_optional.dolock();
			for_iterator_optional.production_kind kind = (for_iterator_optional.production_kind) p_for_iterator_optional.kind;
			p_for_iterator_optional.turn_reset ();
			if (Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_for_iterator_optional))
			switch (kind)
			{
				case for_iterator_optional.production_kind.g_for_iterator_optional_1:
					// traverse syntax tree node associated with production
					// for-iterator-optional: %empty

				break;
				case for_iterator_optional.production_kind.g_for_iterator_optional_2:
					// traverse syntax tree node associated with production
					// for-iterator-optional: for-iterator

					if (Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_iterator_optional))
						Traverse (p_for_iterator_optional.m_for_iterator);
					p_for_iterator_optional.turn_inc ();
					Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_for_iterator_optional);
				break;
			}
			Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_for_iterator_optional);
			p_for_iterator_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule for-iterator-optional
		//

		public void TraverseCommon (for_iterator_optional p_for_iterator_optional)
		{
			for_iterator_optional.production_kind kind = (for_iterator_optional.production_kind) p_for_iterator_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_for_iterator_optional))
			switch (kind)
			{
				case for_iterator_optional.production_kind.g_for_iterator_optional_1:
					// traverse syntax tree node associated with production
					// for-iterator-optional: %empty

				break;
				case for_iterator_optional.production_kind.g_for_iterator_optional_2:
					// traverse syntax tree node associated with production
					// for-iterator-optional: for-iterator

						TraverseCommon (p_for_iterator_optional.m_for_iterator);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_for_iterator_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule for-iterator-optional

		//
		// create syntax tree node associated with production
		// for-iterator-optional: %empty

		//

		public for_iterator_optional for_iterator_optional_1 ()
		{
			for_iterator_optional p_for_iterator_optional_ref = new for_iterator_optional();
			Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_iterator_optional.production_kind.g_for_iterator_optional_1, p_for_iterator_optional_ref);
			return p_for_iterator_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// for-iterator-optional: for-iterator

		//

		public for_iterator_optional for_iterator_optional_2 (for_iterator p_for_iterator)
		{
			for_iterator_optional p_for_iterator_optional_ref = new for_iterator_optional(p_for_iterator);
			p_for_iterator.parent = p_for_iterator_optional_ref;
			Raise_for_iterator_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, for_iterator_optional.production_kind.g_for_iterator_optional_2, p_for_iterator_optional_ref);
			return p_for_iterator_optional_ref;
		}
		#endregion
	};
}
