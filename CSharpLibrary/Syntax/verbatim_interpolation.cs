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
	// class associated with syntax rule verbatim_interpolation
	//

	[DataContract]
	public class	verbatim_interpolation : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule verbatim_interpolation
		public enum production_kind : ushort	// enumerated production(s) of syntax rule verbatim_interpolation
		{
			g_verbatim_interpolation_1 = 1,	// expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

		};
		#endregion
		#region production markers associated with the syntax rule verbatim_interpolation

		// markers associated with production: verbatim_interpolation -> expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

		public enum production_marker_1 : ushort
		{
			m_expression,
			m_interpolation_minimum_width_optional,
			m_Verbatim_Interpolation_Format_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule verbatim_interpolation

		// Constructor declaration(s) associated with production(s) of syntax rule verbatim_interpolation

		//
		// Constructor associated with the following production(s)
		// verbatim_interpolation -> expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

		//

		public verbatim_interpolation (expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional) : base ((uint) ProductionID._verbatim_interpolation_ID, (uint) production_kind.g_verbatim_interpolation_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_expression = p_expression;
			children[1] = m_interpolation_minimum_width_optional = p_interpolation_minimum_width_optional;
			children[2] = m_Verbatim_Interpolation_Format_optional = p_Verbatim_Interpolation_Format_optional;
		}

		public verbatim_interpolation () { }

		// Copy constructor

		public verbatim_interpolation (verbatim_interpolation p_verbatim_interpolation) : base (p_verbatim_interpolation.id, p_verbatim_interpolation.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_verbatim_interpolation.appInfo;
			switch ((production_kind) p_verbatim_interpolation.kind)
			{
				case production_kind.g_verbatim_interpolation_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_expression = (p_verbatim_interpolation.m_expression != null) ? new expression (p_verbatim_interpolation.m_expression) : null) != null) m_expression.parent = this;
					if ((children [1] = m_interpolation_minimum_width_optional = (p_verbatim_interpolation.m_interpolation_minimum_width_optional != null) ? new interpolation_minimum_width_optional (p_verbatim_interpolation.m_interpolation_minimum_width_optional) : null) != null) m_interpolation_minimum_width_optional.parent = this;
					if ((children [2] = m_Verbatim_Interpolation_Format_optional = (p_verbatim_interpolation.m_Verbatim_Interpolation_Format_optional != null) ? new Verbatim_Interpolation_Format_optional (p_verbatim_interpolation.m_Verbatim_Interpolation_Format_optional) : null) != null) m_Verbatim_Interpolation_Format_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "verbatim_interpolation" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new verbatim_interpolation (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();
			m_interpolation_minimum_width_optional?.Dispose ();
			m_Verbatim_Interpolation_Format_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule verbatim_interpolation

		// Content changing function(s) associated with production(s) of syntax rule verbatim_interpolation

		//
		// Content changing function associated with following production(s)
		// verbatim_interpolation -> expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

		//

		public void change(expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_verbatim_interpolation_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_expression = p_expression;
			children [1] = m_interpolation_minimum_width_optional = p_interpolation_minimum_width_optional;
			children [2] = m_Verbatim_Interpolation_Format_optional = p_Verbatim_Interpolation_Format_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule verbatim_interpolation
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_interpolation_minimum_width_optional != null) && m_interpolation_minimum_width_optional.checkInclusion (element) ||
				(m_Verbatim_Interpolation_Format_optional != null) && m_Verbatim_Interpolation_Format_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule verbatim_interpolation

		//
		// emit production tree node associated with any production of syntax rule verbatim_interpolation
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_verbatim_interpolation_1:
					// emit syntax tree node associated with production
					// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_interpolation_minimum_width_optional.Emit (depth - 1);
					s += " ";
					s += m_Verbatim_Interpolation_Format_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule verbatim_interpolation
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "verbatim_interpolation (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_verbatim_interpolation_1:
					// emit syntax tree node associated with production
					// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_interpolation_minimum_width_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_Verbatim_Interpolation_Format_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule verbatim_interpolation

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule verbatim_interpolation with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			verbatim_interpolation.production_kind kind = (verbatim_interpolation.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case verbatim_interpolation.production_kind.g_verbatim_interpolation_1:
					// traverse syntax tree node associated with production
					// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

						m_expression.Visit (visitor, appData);
						m_interpolation_minimum_width_optional.Visit (visitor, appData);
						m_Verbatim_Interpolation_Format_optional.Visit (visitor, appData);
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
			m_Verbatim_Interpolation_Format_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule verbatim_interpolation
		//

		public void _init ()
		{
			m_expression = null;
			m_interpolation_minimum_width_optional = null;
			m_Verbatim_Interpolation_Format_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule verbatim_interpolation

		// counter of all nodes associated with syntax rule verbatim_interpolation
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule verbatim_interpolation
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_interpolation_minimum_width_optional")] public interpolation_minimum_width_optional m_interpolation_minimum_width_optional { get; private set; }
		[DataMember (Name = "m_Verbatim_Interpolation_Format_optional")] public Verbatim_Interpolation_Format_optional m_Verbatim_Interpolation_Format_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule verbatim_interpolation

		// delegate function (callback) prototype associated with syntax rule verbatim_interpolation
		public delegate bool verbatim_interpolation_Callback (SyntaxTreeCallbackReason reason, verbatim_interpolation.production_kind kind, verbatim_interpolation p_verbatim_interpolation);

		// event associated with syntax rule verbatim_interpolation
		public event verbatim_interpolation_Callback verbatim_interpolation_Event;

		// event trigger associated with syntax rule verbatim_interpolation
		public bool Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason reason, verbatim_interpolation.production_kind kind, verbatim_interpolation p_verbatim_interpolation)
		{
			bool? status = verbatim_interpolation_Event?.Invoke (reason, kind, p_verbatim_interpolation);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule verbatim_interpolation
		//
		// traverse syntax tree node associated with any production of syntax rule verbatim_interpolation
		//

		public void Traverse (verbatim_interpolation p_verbatim_interpolation)
		{
			if (p_verbatim_interpolation.isLocked())
				return;
			p_verbatim_interpolation.dolock();
			verbatim_interpolation.production_kind kind = (verbatim_interpolation.production_kind) p_verbatim_interpolation.kind;
			p_verbatim_interpolation.turn_reset ();
			if (Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_verbatim_interpolation))
			switch (kind)
			{
				case verbatim_interpolation.production_kind.g_verbatim_interpolation_1:
					// traverse syntax tree node associated with production
					// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

					if (Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_verbatim_interpolation))
						Traverse (p_verbatim_interpolation.m_expression);
					p_verbatim_interpolation.turn_inc ();
					if (Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_verbatim_interpolation))
						Traverse (p_verbatim_interpolation.m_interpolation_minimum_width_optional);
					p_verbatim_interpolation.turn_inc ();
					if (Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_verbatim_interpolation))
						Traverse (p_verbatim_interpolation.m_Verbatim_Interpolation_Format_optional);
					p_verbatim_interpolation.turn_inc ();
					Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_verbatim_interpolation);
				break;
			}
			Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_verbatim_interpolation);
			p_verbatim_interpolation.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule verbatim_interpolation
		//

		public void TraverseCommon (verbatim_interpolation p_verbatim_interpolation)
		{
			verbatim_interpolation.production_kind kind = (verbatim_interpolation.production_kind) p_verbatim_interpolation.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_verbatim_interpolation))
			switch (kind)
			{
				case verbatim_interpolation.production_kind.g_verbatim_interpolation_1:
					// traverse syntax tree node associated with production
					// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

						TraverseCommon (p_verbatim_interpolation.m_expression);
						TraverseCommon (p_verbatim_interpolation.m_interpolation_minimum_width_optional);
						TraverseCommon (p_verbatim_interpolation.m_Verbatim_Interpolation_Format_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_verbatim_interpolation);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule verbatim_interpolation

		//
		// create syntax tree node associated with production
		// verbatim_interpolation: expression interpolation-minimum-width-optional Verbatim-Interpolation-Format-optional

		//

		public verbatim_interpolation verbatim_interpolation_1 (expression p_expression, interpolation_minimum_width_optional p_interpolation_minimum_width_optional, Verbatim_Interpolation_Format_optional p_Verbatim_Interpolation_Format_optional)
		{
			verbatim_interpolation p_verbatim_interpolation_ref = new verbatim_interpolation(p_expression, p_interpolation_minimum_width_optional, p_Verbatim_Interpolation_Format_optional);
			p_expression.parent = p_verbatim_interpolation_ref;
			p_interpolation_minimum_width_optional.parent = p_verbatim_interpolation_ref;
			p_Verbatim_Interpolation_Format_optional.parent = p_verbatim_interpolation_ref;
			Raise_verbatim_interpolation_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, verbatim_interpolation.production_kind.g_verbatim_interpolation_1, p_verbatim_interpolation_ref);
			return p_verbatim_interpolation_ref;
		}
		#endregion
	};
}
