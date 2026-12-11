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
	// class associated with syntax rule regular-interpolation
	//

	[DataContract]
	public class	regular_interpolation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule regular-interpolation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule regular-interpolation
		{
			g_regular_interpolation_1 = 1,	// expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

		};
		#endregion
		#region production markers associated with the syntax rule regular-interpolation

		// markers associated with production: regular-interpolation -> expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_interpolation_minimum_width_optional,
			m_Regular_Interpolation_Format_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule regular-interpolation

		// Constructor declaration(s) associated with production(s) of syntax rule regular-interpolation

		//
		// Constructor associated with the following production(s)
		// regular-interpolation -> expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

		//

		public regular_interpolation (expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Regular_Interpolation_Format_optional p_Regular_Interpolation_Format_optional) : base ((uint) ProductionID._regular_interpolation_ID, (uint) production_kind.g_regular_interpolation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_expression = p_expression;
			children[1] = m_interpolation_minimum_width_optional = p_interpolation_minimum_width_optional;
			children[2] = m_Regular_Interpolation_Format_optional = p_Regular_Interpolation_Format_optional;
		}

		public regular_interpolation () { }

		// Copy constructor

		public regular_interpolation (regular_interpolation p_regular_interpolation) : base (p_regular_interpolation.id, p_regular_interpolation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_regular_interpolation.appInfo;
			switch ((production_kind) p_regular_interpolation.kind)
			{
				case production_kind.g_regular_interpolation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_expression = (p_regular_interpolation.m_expression != null) ? new expression (p_regular_interpolation.m_expression) : null) != null) m_expression.parent = this;
					if ((children [1] = m_interpolation_minimum_width_optional = (p_regular_interpolation.m_interpolation_minimum_width_optional != null) ? new interpolation_minimum_width_optional (p_regular_interpolation.m_interpolation_minimum_width_optional) : null) != null) m_interpolation_minimum_width_optional.parent = this;
					if ((children [2] = m_Regular_Interpolation_Format_optional = (p_regular_interpolation.m_Regular_Interpolation_Format_optional != null) ? new Regular_Interpolation_Format_optional (p_regular_interpolation.m_Regular_Interpolation_Format_optional) : null) != null) m_Regular_Interpolation_Format_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "regular_interpolation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new regular_interpolation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_interpolation_minimum_width_optional?.Dispose ();
			m_Regular_Interpolation_Format_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule regular-interpolation

		// Content changing function(s) associated with production(s) of syntax rule regular-interpolation

		//
		// Content changing function associated with following production(s)
		// regular-interpolation -> expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

		//

		public void change(expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Regular_Interpolation_Format_optional p_Regular_Interpolation_Format_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_regular_interpolation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_expression = p_expression;
			children [1] = m_interpolation_minimum_width_optional = p_interpolation_minimum_width_optional;
			children [2] = m_Regular_Interpolation_Format_optional = p_Regular_Interpolation_Format_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule regular-interpolation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_interpolation_minimum_width_optional != null) && m_interpolation_minimum_width_optional.checkInclusion (element) ||
				(m_Regular_Interpolation_Format_optional != null) && m_Regular_Interpolation_Format_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule regular-interpolation

		//
		// emit production tree node associated with any production of syntax rule regular-interpolation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_regular_interpolation_1:
					// emit syntax tree node associated with production
					// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_interpolation_minimum_width_optional.Emit (depth - 1);
					s += " ";
					s += m_Regular_Interpolation_Format_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule regular-interpolation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "regular_interpolation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_regular_interpolation_1:
					// emit syntax tree node associated with production
					// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interpolation_minimum_width_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_Regular_Interpolation_Format_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule regular-interpolation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule regular-interpolation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			regular_interpolation.production_kind kind = (regular_interpolation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case regular_interpolation.production_kind.g_regular_interpolation_1:
					// traverse syntax tree node associated with production
					// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

						m_expression.Visit (visitor, appData);
						m_interpolation_minimum_width_optional.Visit (visitor, appData);
						m_Regular_Interpolation_Format_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
			m_interpolation_minimum_width_optional?.reparent (this);
			m_Regular_Interpolation_Format_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule regular-interpolation
		//

		public void _init ()
		{
			m_expression = null;
			m_interpolation_minimum_width_optional = null;
			m_Regular_Interpolation_Format_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule regular-interpolation

		// counter of all nodes associated with syntax rule regular-interpolation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule regular-interpolation
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_interpolation_minimum_width_optional")] public interpolation_minimum_width_optional m_interpolation_minimum_width_optional { get; private set; }
		[DataMember (Name = "m_Regular_Interpolation_Format_optional")] public Regular_Interpolation_Format_optional m_Regular_Interpolation_Format_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule regular-interpolation

		// delegate function (callback) prototype associated with syntax rule regular-interpolation
		public delegate bool regular_interpolation_Callback (SyntaxTreeCallbackReason reason, regular_interpolation.production_kind kind, regular_interpolation p_regular_interpolation);

		// event associated with syntax rule regular-interpolation
		public event regular_interpolation_Callback regular_interpolation_Event;

		// event trigger associated with syntax rule regular-interpolation
		public bool Raise_regular_interpolation_Event (SyntaxTreeCallbackReason reason, regular_interpolation.production_kind kind, regular_interpolation p_regular_interpolation)
		{
			bool? status = regular_interpolation_Event?.Invoke (reason, kind, p_regular_interpolation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule regular-interpolation
		//
		// traverse syntax tree node associated with any production of syntax rule regular-interpolation
		//

		public void Traverse (regular_interpolation p_regular_interpolation)
		{
			if (p_regular_interpolation.isLocked())
				return;
			p_regular_interpolation.dolock();
			regular_interpolation.production_kind kind = (regular_interpolation.production_kind) p_regular_interpolation.kind;
			p_regular_interpolation.turn_reset ();
			if (Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_regular_interpolation))
			switch (kind)
			{
				case regular_interpolation.production_kind.g_regular_interpolation_1:
					// traverse syntax tree node associated with production
					// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

					if (Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_regular_interpolation))
						Traverse (p_regular_interpolation.m_expression);
					p_regular_interpolation.turn_inc ();
					if (Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_regular_interpolation))
						Traverse (p_regular_interpolation.m_interpolation_minimum_width_optional);
					p_regular_interpolation.turn_inc ();
					if (Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_regular_interpolation))
						Traverse (p_regular_interpolation.m_Regular_Interpolation_Format_optional);
					p_regular_interpolation.turn_inc ();
					Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_regular_interpolation);
				break;
			}
			Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_regular_interpolation);
			p_regular_interpolation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule regular-interpolation
		//

		public void TraverseCommon (regular_interpolation p_regular_interpolation)
		{
			regular_interpolation.production_kind kind = (regular_interpolation.production_kind) p_regular_interpolation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_regular_interpolation))
			switch (kind)
			{
				case regular_interpolation.production_kind.g_regular_interpolation_1:
					// traverse syntax tree node associated with production
					// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

						TraverseCommon (p_regular_interpolation.m_expression);
						TraverseCommon (p_regular_interpolation.m_interpolation_minimum_width_optional);
						TraverseCommon (p_regular_interpolation.m_Regular_Interpolation_Format_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_regular_interpolation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule regular-interpolation

		//
		// create syntax tree node associated with production
		// regular-interpolation: expression interpolation-minimum-width-optional Regular-Interpolation-Format-optional

		//

		public regular_interpolation regular_interpolation_1 (expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Regular_Interpolation_Format_optional p_Regular_Interpolation_Format_optional)
		{
			regular_interpolation p_regular_interpolation_ref = new regular_interpolation(p_expression, p_interpolation_minimum_width_optional, p_Regular_Interpolation_Format_optional);
			p_expression.parent = p_regular_interpolation_ref;
			p_interpolation_minimum_width_optional.parent = p_regular_interpolation_ref;
			p_Regular_Interpolation_Format_optional.parent = p_regular_interpolation_ref;
			Raise_regular_interpolation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, regular_interpolation.production_kind.g_regular_interpolation_1, p_regular_interpolation_ref);
			return p_regular_interpolation_ref;
		}
		#endregion
	};
}
