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
	// class associated with syntax rule ordering-direction-optional
	//

	[DataContract]
	public class	ordering_direction_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ordering-direction-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ordering-direction-optional
		{
			g_ordering_direction_optional_1 = 1,	// %empty

			g_ordering_direction_optional_2 = 2,	// ordering-direction

		};
		#endregion
		#region production markers associated with the syntax rule ordering-direction-optional

		// markers associated with production: ordering-direction-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: ordering-direction-optional -> ordering-direction

		public enum production_marker_2 : ushort
		{
			m_ordering_direction,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ordering-direction-optional

		// Constructor declaration(s) associated with production(s) of syntax rule ordering-direction-optional

		//
		// Constructor associated with the following production(s)
		// ordering-direction-optional -> %empty

		//

		public ordering_direction_optional () : base ((uint) ProductionID._ordering_direction_optional_ID, (uint) production_kind.g_ordering_direction_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// ordering-direction-optional -> ordering-direction

		//

		public ordering_direction_optional (ordering_direction p_ordering_direction) : base ((uint) ProductionID._ordering_direction_optional_ID, (uint) production_kind.g_ordering_direction_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ordering_direction = p_ordering_direction;
		}

		// Copy constructor

		public ordering_direction_optional (ordering_direction_optional p_ordering_direction_optional) : base (p_ordering_direction_optional.id, p_ordering_direction_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ordering_direction_optional.appInfo;
			switch ((production_kind) p_ordering_direction_optional.kind)
			{
				case production_kind.g_ordering_direction_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_ordering_direction_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ordering_direction = (p_ordering_direction_optional.m_ordering_direction != null) ? new ordering_direction (p_ordering_direction_optional.m_ordering_direction) : null) != null) m_ordering_direction.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ordering_direction_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ordering_direction_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ordering_direction?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ordering-direction-optional

		// Content changing function(s) associated with production(s) of syntax rule ordering-direction-optional

		//
		// Content changing function associated with following production(s)
		// ordering-direction-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_ordering_direction_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// ordering-direction-optional -> ordering-direction

		//

		public void change(ordering_direction p_ordering_direction)
		{
			_init ();
			this.kind = (uint) production_kind.g_ordering_direction_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ordering_direction = p_ordering_direction;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ordering-direction-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ordering_direction != null) && m_ordering_direction.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ordering-direction-optional

		//
		// emit production tree node associated with any production of syntax rule ordering-direction-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ordering_direction_optional_1:
					// emit syntax tree node associated with production
					// ordering-direction-optional: %empty

				break;
				case production_kind.g_ordering_direction_optional_2:
					// emit syntax tree node associated with production
					// ordering-direction-optional: ordering-direction

					s += m_ordering_direction.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ordering-direction-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ordering_direction_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ordering_direction_optional_1:
					// emit syntax tree node associated with production
					// ordering-direction-optional: %empty

				break;
				case production_kind.g_ordering_direction_optional_2:
					// emit syntax tree node associated with production
					// ordering-direction-optional: ordering-direction

					s += m_ordering_direction.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ordering-direction-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ordering_direction_optional.production_kind kind = (ordering_direction_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_1:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: %empty

				break;
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_2:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: ordering-direction

						m_ordering_direction.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ordering_direction?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ordering-direction-optional
		//

		public void _init ()
		{
			m_ordering_direction = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ordering-direction-optional

		// counter of all nodes associated with syntax rule ordering-direction-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ordering-direction-optional
		[DataMember (Name = "m_ordering_direction")] public ordering_direction m_ordering_direction { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ordering-direction-optional

		// delegate function (callback) prototype associated with syntax rule ordering-direction-optional
		public delegate bool ordering_direction_optional_Callback (SyntaxTreeCallbackReason reason, ordering_direction_optional.production_kind kind, ordering_direction_optional p_ordering_direction_optional);

		// event associated with syntax rule ordering-direction-optional
		public event ordering_direction_optional_Callback ordering_direction_optional_Event;

		// event trigger associated with syntax rule ordering-direction-optional
		public bool Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason reason, ordering_direction_optional.production_kind kind, ordering_direction_optional p_ordering_direction_optional)
		{
			bool? status = ordering_direction_optional_Event?.Invoke (reason, kind, p_ordering_direction_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ordering-direction-optional
		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction-optional
		//

		public void Traverse (ordering_direction_optional p_ordering_direction_optional)
		{
			if (p_ordering_direction_optional.isLocked())
				return;
			p_ordering_direction_optional.dolock();
			ordering_direction_optional.production_kind kind = (ordering_direction_optional.production_kind) p_ordering_direction_optional.kind;
			p_ordering_direction_optional.turn_reset ();
			if (Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ordering_direction_optional))
			switch (kind)
			{
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_1:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: %empty

				break;
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_2:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: ordering-direction

					if (Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ordering_direction_optional))
						Traverse (p_ordering_direction_optional.m_ordering_direction);
					p_ordering_direction_optional.turn_inc ();
					Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ordering_direction_optional);
				break;
			}
			Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ordering_direction_optional);
			p_ordering_direction_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ordering-direction-optional
		//

		public void TraverseCommon (ordering_direction_optional p_ordering_direction_optional)
		{
			ordering_direction_optional.production_kind kind = (ordering_direction_optional.production_kind) p_ordering_direction_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ordering_direction_optional))
			switch (kind)
			{
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_1:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: %empty

				break;
				case ordering_direction_optional.production_kind.g_ordering_direction_optional_2:
					// traverse syntax tree node associated with production
					// ordering-direction-optional: ordering-direction

						TraverseCommon (p_ordering_direction_optional.m_ordering_direction);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ordering_direction_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ordering-direction-optional

		//
		// create syntax tree node associated with production
		// ordering-direction-optional: %empty

		//

		public ordering_direction_optional ordering_direction_optional_1 ()
		{
			ordering_direction_optional p_ordering_direction_optional_ref = new ordering_direction_optional();
			Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ordering_direction_optional.production_kind.g_ordering_direction_optional_1, p_ordering_direction_optional_ref);
			return p_ordering_direction_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// ordering-direction-optional: ordering-direction

		//

		public ordering_direction_optional ordering_direction_optional_2 (ordering_direction p_ordering_direction)
		{
			ordering_direction_optional p_ordering_direction_optional_ref = new ordering_direction_optional(p_ordering_direction);
			p_ordering_direction.parent = p_ordering_direction_optional_ref;
			Raise_ordering_direction_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ordering_direction_optional.production_kind.g_ordering_direction_optional_2, p_ordering_direction_optional_ref);
			return p_ordering_direction_optional_ref;
		}
		#endregion
	};
}
