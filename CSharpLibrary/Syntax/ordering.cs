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
	// class associated with syntax rule ordering
	//

	[DataContract]
	public class	ordering : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ordering
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ordering
		{
			g_ordering_1 = 1,	// expression ordering-direction-optional

		};
		#endregion
		#region production markers associated with the syntax rule ordering

		// markers associated with production: ordering -> expression ordering-direction-optional

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_ordering_direction_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ordering

		// Constructor declaration(s) associated with production(s) of syntax rule ordering

		//
		// Constructor associated with the following production(s)
		// ordering -> expression ordering-direction-optional

		//

		public ordering (expression p_expression, ordering_direction_optional p_ordering_direction_optional) : base ((uint) ProductionID._ordering_ID, (uint) production_kind.g_ordering_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_expression = p_expression;
			children[1] = m_ordering_direction_optional = p_ordering_direction_optional;
		}

		public ordering () { }

		// Copy constructor

		public ordering (ordering p_ordering) : base (p_ordering.id, p_ordering.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ordering.appInfo;
			switch ((production_kind) p_ordering.kind)
			{
				case production_kind.g_ordering_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_expression = (p_ordering.m_expression != null) ? new expression (p_ordering.m_expression) : null) != null) m_expression.parent = this;
					if ((children [1] = m_ordering_direction_optional = (p_ordering.m_ordering_direction_optional != null) ? new ordering_direction_optional (p_ordering.m_ordering_direction_optional) : null) != null) m_ordering_direction_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ordering" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ordering (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_ordering_direction_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ordering

		// Content changing function(s) associated with production(s) of syntax rule ordering

		//
		// Content changing function associated with following production(s)
		// ordering -> expression ordering-direction-optional

		//

		public void change(expression p_expression, ordering_direction_optional p_ordering_direction_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_ordering_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_expression = p_expression;
			children [1] = m_ordering_direction_optional = p_ordering_direction_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ordering
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_ordering_direction_optional != null) && m_ordering_direction_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ordering

		//
		// emit production tree node associated with any production of syntax rule ordering
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ordering_1:
					// emit syntax tree node associated with production
					// ordering: expression ordering-direction-optional

					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_ordering_direction_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ordering
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ordering (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ordering_1:
					// emit syntax tree node associated with production
					// ordering: expression ordering-direction-optional

					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_ordering_direction_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ordering

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ordering with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ordering.production_kind kind = (ordering.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ordering.production_kind.g_ordering_1:
					// traverse syntax tree node associated with production
					// ordering: expression ordering-direction-optional

						m_expression.Visit (visitor, appData);
						m_ordering_direction_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
			m_ordering_direction_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ordering
		//

		public void _init ()
		{
			m_expression = null;
			m_ordering_direction_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ordering

		// counter of all nodes associated with syntax rule ordering
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ordering
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_ordering_direction_optional")] public ordering_direction_optional m_ordering_direction_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ordering

		// delegate function (callback) prototype associated with syntax rule ordering
		public delegate bool ordering_Callback (SyntaxTreeCallbackReason reason, ordering.production_kind kind, ordering p_ordering);

		// event associated with syntax rule ordering
		public event ordering_Callback ordering_Event;

		// event trigger associated with syntax rule ordering
		public bool Raise_ordering_Event (SyntaxTreeCallbackReason reason, ordering.production_kind kind, ordering p_ordering)
		{
			bool? status = ordering_Event?.Invoke (reason, kind, p_ordering);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ordering
		//
		// traverse syntax tree node associated with any production of syntax rule ordering
		//

		public void Traverse (ordering p_ordering)
		{
			if (p_ordering.isLocked())
				return;
			p_ordering.dolock();
			ordering.production_kind kind = (ordering.production_kind) p_ordering.kind;
			p_ordering.turn_reset ();
			if (Raise_ordering_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ordering))
			switch (kind)
			{
				case ordering.production_kind.g_ordering_1:
					// traverse syntax tree node associated with production
					// ordering: expression ordering-direction-optional

					if (Raise_ordering_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ordering))
						Traverse (p_ordering.m_expression);
					p_ordering.turn_inc ();
					if (Raise_ordering_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ordering))
						Traverse (p_ordering.m_ordering_direction_optional);
					p_ordering.turn_inc ();
					Raise_ordering_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ordering);
				break;
			}
			Raise_ordering_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ordering);
			p_ordering.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ordering
		//

		public void TraverseCommon (ordering p_ordering)
		{
			ordering.production_kind kind = (ordering.production_kind) p_ordering.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ordering))
			switch (kind)
			{
				case ordering.production_kind.g_ordering_1:
					// traverse syntax tree node associated with production
					// ordering: expression ordering-direction-optional

						TraverseCommon (p_ordering.m_expression);
						TraverseCommon (p_ordering.m_ordering_direction_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ordering);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ordering

		//
		// create syntax tree node associated with production
		// ordering: expression ordering-direction-optional

		//

		public ordering ordering_1 (expression p_expression, ordering_direction_optional p_ordering_direction_optional)
		{
			ordering p_ordering_ref = new ordering(p_expression, p_ordering_direction_optional);
			p_expression.parent = p_ordering_ref;
			p_ordering_direction_optional.parent = p_ordering_ref;
			Raise_ordering_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ordering.production_kind.g_ordering_1, p_ordering_ref);
			return p_ordering_ref;
		}
		#endregion
	};
}
