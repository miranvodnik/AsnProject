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
	// class associated with syntax rule simple-name
	//

	[DataContract]
	public class	simple_name : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule simple-name
		public enum production_kind : ushort	// enumerated production(s) of syntax rule simple-name
		{
			g_simple_name_1 = 1,	// identifier type-argument-list-optional

		};
		#endregion
		#region production markers associated with the syntax rule simple-name

		// markers associated with production: simple-name -> identifier type-argument-list-optional

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_type_argument_list_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule simple-name

		// Constructor declaration(s) associated with production(s) of syntax rule simple-name

		//
		// Constructor associated with the following production(s)
		// simple-name -> identifier type-argument-list-optional

		//

		public simple_name (identifier p_identifier, type_argument_list_optional p_type_argument_list_optional) : base ((uint) ProductionID._simple_name_ID, (uint) production_kind.g_simple_name_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_identifier = p_identifier;
			children[1] = m_type_argument_list_optional = p_type_argument_list_optional;
		}

		public simple_name () { }

		// Copy constructor

		public simple_name (simple_name p_simple_name) : base (p_simple_name.id, p_simple_name.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_simple_name.appInfo;
			switch ((production_kind) p_simple_name.kind)
			{
				case production_kind.g_simple_name_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_identifier = (p_simple_name.m_identifier != null) ? new identifier (p_simple_name.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_type_argument_list_optional = (p_simple_name.m_type_argument_list_optional != null) ? new type_argument_list_optional (p_simple_name.m_type_argument_list_optional) : null) != null) m_type_argument_list_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "simple_name" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new simple_name (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_type_argument_list_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule simple-name

		// Content changing function(s) associated with production(s) of syntax rule simple-name

		//
		// Content changing function associated with following production(s)
		// simple-name -> identifier type-argument-list-optional

		//

		public void change(identifier p_identifier, type_argument_list_optional p_type_argument_list_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_simple_name_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_identifier = p_identifier;
			children [1] = m_type_argument_list_optional = p_type_argument_list_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule simple-name
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_type_argument_list_optional != null) && m_type_argument_list_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule simple-name

		//
		// emit production tree node associated with any production of syntax rule simple-name
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_simple_name_1:
					// emit syntax tree node associated with production
					// simple-name: identifier type-argument-list-optional

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_type_argument_list_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule simple-name
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "simple_name (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_simple_name_1:
					// emit syntax tree node associated with production
					// simple-name: identifier type-argument-list-optional

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_type_argument_list_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule simple-name

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule simple-name with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			simple_name.production_kind kind = (simple_name.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case simple_name.production_kind.g_simple_name_1:
					// traverse syntax tree node associated with production
					// simple-name: identifier type-argument-list-optional

						m_identifier.Visit (visitor, appData);
						m_type_argument_list_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_type_argument_list_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule simple-name
		//

		public void _init ()
		{
			m_identifier = null;
			m_type_argument_list_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule simple-name

		// counter of all nodes associated with syntax rule simple-name
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule simple-name
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_type_argument_list_optional")] public type_argument_list_optional m_type_argument_list_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule simple-name

		// delegate function (callback) prototype associated with syntax rule simple-name
		public delegate bool simple_name_Callback (SyntaxTreeCallbackReason reason, simple_name.production_kind kind, simple_name p_simple_name);

		// event associated with syntax rule simple-name
		public event simple_name_Callback simple_name_Event;

		// event trigger associated with syntax rule simple-name
		public bool Raise_simple_name_Event (SyntaxTreeCallbackReason reason, simple_name.production_kind kind, simple_name p_simple_name)
		{
			bool? status = simple_name_Event?.Invoke (reason, kind, p_simple_name);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule simple-name
		//
		// traverse syntax tree node associated with any production of syntax rule simple-name
		//

		public void Traverse (simple_name p_simple_name)
		{
			if (p_simple_name.isLocked())
				return;
			p_simple_name.dolock();
			simple_name.production_kind kind = (simple_name.production_kind) p_simple_name.kind;
			p_simple_name.turn_reset ();
			if (Raise_simple_name_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_simple_name))
			switch (kind)
			{
				case simple_name.production_kind.g_simple_name_1:
					// traverse syntax tree node associated with production
					// simple-name: identifier type-argument-list-optional

					if (Raise_simple_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_name))
						Traverse (p_simple_name.m_identifier);
					p_simple_name.turn_inc ();
					if (Raise_simple_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_name))
						Traverse (p_simple_name.m_type_argument_list_optional);
					p_simple_name.turn_inc ();
					Raise_simple_name_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_simple_name);
				break;
			}
			Raise_simple_name_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_simple_name);
			p_simple_name.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule simple-name
		//

		public void TraverseCommon (simple_name p_simple_name)
		{
			simple_name.production_kind kind = (simple_name.production_kind) p_simple_name.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_simple_name))
			switch (kind)
			{
				case simple_name.production_kind.g_simple_name_1:
					// traverse syntax tree node associated with production
					// simple-name: identifier type-argument-list-optional

						TraverseCommon (p_simple_name.m_identifier);
						TraverseCommon (p_simple_name.m_type_argument_list_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_simple_name);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule simple-name

		//
		// create syntax tree node associated with production
		// simple-name: identifier type-argument-list-optional

		//

		public simple_name simple_name_1 (identifier p_identifier, type_argument_list_optional p_type_argument_list_optional)
		{
			simple_name p_simple_name_ref = new simple_name(p_identifier, p_type_argument_list_optional);
			p_identifier.parent = p_simple_name_ref;
			p_type_argument_list_optional.parent = p_simple_name_ref;
			Raise_simple_name_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, simple_name.production_kind.g_simple_name_1, p_simple_name_ref);
			return p_simple_name_ref;
		}
		#endregion
	};
}
