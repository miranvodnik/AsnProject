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
	// class associated with syntax rule declaration-pattern
	//

	[DataContract]
	public class	declaration_pattern : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule declaration-pattern
		public enum production_kind : ushort	// enumerated production(s) of syntax rule declaration-pattern
		{
			g_declaration_pattern_1 = 1,	// type simple-designation

		};
		#endregion
		#region production markers associated with the syntax rule declaration-pattern

		// markers associated with production: declaration-pattern -> type simple-designation

		public enum production_marker_1 : ushort
		{
			m_type,
			m_simple_designation,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule declaration-pattern

		// Constructor declaration(s) associated with production(s) of syntax rule declaration-pattern

		//
		// Constructor associated with the following production(s)
		// declaration-pattern -> type simple-designation

		//

		public declaration_pattern (type p_type, simple_designation p_simple_designation) : base ((uint) ProductionID._declaration_pattern_ID, (uint) production_kind.g_declaration_pattern_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_type = p_type;
			children[1] = m_simple_designation = p_simple_designation;
		}

		public declaration_pattern () { }

		// Copy constructor

		public declaration_pattern (declaration_pattern p_declaration_pattern) : base (p_declaration_pattern.id, p_declaration_pattern.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_declaration_pattern.appInfo;
			switch ((production_kind) p_declaration_pattern.kind)
			{
				case production_kind.g_declaration_pattern_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_type = (p_declaration_pattern.m_type != null) ? new type (p_declaration_pattern.m_type) : null) != null) m_type.parent = this;
					if ((children [1] = m_simple_designation = (p_declaration_pattern.m_simple_designation != null) ? new simple_designation (p_declaration_pattern.m_simple_designation) : null) != null) m_simple_designation.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "declaration_pattern" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new declaration_pattern (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_type?.Dispose ();
			m_simple_designation?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule declaration-pattern

		// Content changing function(s) associated with production(s) of syntax rule declaration-pattern

		//
		// Content changing function associated with following production(s)
		// declaration-pattern -> type simple-designation

		//

		public void change(type p_type, simple_designation p_simple_designation)
		{
			_init ();
			this.kind = (uint) production_kind.g_declaration_pattern_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_type = p_type;
			children [1] = m_simple_designation = p_simple_designation;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule declaration-pattern
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_simple_designation != null) && m_simple_designation.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule declaration-pattern

		//
		// emit production tree node associated with any production of syntax rule declaration-pattern
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_declaration_pattern_1:
					// emit syntax tree node associated with production
					// declaration-pattern: type simple-designation

					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_simple_designation.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule declaration-pattern
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "declaration_pattern (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_declaration_pattern_1:
					// emit syntax tree node associated with production
					// declaration-pattern: type simple-designation

					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_simple_designation.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule declaration-pattern

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-pattern with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			declaration_pattern.production_kind kind = (declaration_pattern.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case declaration_pattern.production_kind.g_declaration_pattern_1:
					// traverse syntax tree node associated with production
					// declaration-pattern: type simple-designation

						m_type.Visit (visitor, appData);
						m_simple_designation.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_type?.reparent (this);
			m_simple_designation?.reparent (this);
		}

		//
		// initialize object associated with syntax rule declaration-pattern
		//

		public void _init ()
		{
			m_type = null;
			m_simple_designation = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule declaration-pattern

		// counter of all nodes associated with syntax rule declaration-pattern
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule declaration-pattern
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_simple_designation")] public simple_designation m_simple_designation { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule declaration-pattern

		// delegate function (callback) prototype associated with syntax rule declaration-pattern
		public delegate bool declaration_pattern_Callback (SyntaxTreeCallbackReason reason, declaration_pattern.production_kind kind, declaration_pattern p_declaration_pattern);

		// event associated with syntax rule declaration-pattern
		public event declaration_pattern_Callback declaration_pattern_Event;

		// event trigger associated with syntax rule declaration-pattern
		public bool Raise_declaration_pattern_Event (SyntaxTreeCallbackReason reason, declaration_pattern.production_kind kind, declaration_pattern p_declaration_pattern)
		{
			bool? status = declaration_pattern_Event?.Invoke (reason, kind, p_declaration_pattern);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule declaration-pattern
		//
		// traverse syntax tree node associated with any production of syntax rule declaration-pattern
		//

		public void Traverse (declaration_pattern p_declaration_pattern)
		{
			if (p_declaration_pattern.isLocked())
				return;
			p_declaration_pattern.dolock();
			declaration_pattern.production_kind kind = (declaration_pattern.production_kind) p_declaration_pattern.kind;
			p_declaration_pattern.turn_reset ();
			if (Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_declaration_pattern))
			switch (kind)
			{
				case declaration_pattern.production_kind.g_declaration_pattern_1:
					// traverse syntax tree node associated with production
					// declaration-pattern: type simple-designation

					if (Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_pattern))
						Traverse (p_declaration_pattern.m_type);
					p_declaration_pattern.turn_inc ();
					if (Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_pattern))
						Traverse (p_declaration_pattern.m_simple_designation);
					p_declaration_pattern.turn_inc ();
					Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_declaration_pattern);
				break;
			}
			Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_declaration_pattern);
			p_declaration_pattern.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule declaration-pattern
		//

		public void TraverseCommon (declaration_pattern p_declaration_pattern)
		{
			declaration_pattern.production_kind kind = (declaration_pattern.production_kind) p_declaration_pattern.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_declaration_pattern))
			switch (kind)
			{
				case declaration_pattern.production_kind.g_declaration_pattern_1:
					// traverse syntax tree node associated with production
					// declaration-pattern: type simple-designation

						TraverseCommon (p_declaration_pattern.m_type);
						TraverseCommon (p_declaration_pattern.m_simple_designation);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_declaration_pattern);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule declaration-pattern

		//
		// create syntax tree node associated with production
		// declaration-pattern: type simple-designation

		//

		public declaration_pattern declaration_pattern_1 (type p_type, simple_designation p_simple_designation)
		{
			declaration_pattern p_declaration_pattern_ref = new declaration_pattern(p_type, p_simple_designation);
			p_type.parent = p_declaration_pattern_ref;
			p_simple_designation.parent = p_declaration_pattern_ref;
			Raise_declaration_pattern_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, declaration_pattern.production_kind.g_declaration_pattern_1, p_declaration_pattern_ref);
			return p_declaration_pattern_ref;
		}
		#endregion
	};
}
