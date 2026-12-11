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
	// class associated with syntax rule constructor-declarator
	//

	[DataContract]
	public class	constructor_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule constructor-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule constructor-declarator
		{
			g_constructor_declarator_1 = 1,	// identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

		};
		#endregion
		#region production markers associated with the syntax rule constructor-declarator

		// markers associated with production: constructor-declarator -> identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

		public enum production_marker_1 : ushort
		{
			m_identifier,
			m_formal_parameter_list_optional,
			m_constructor_initializer_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule constructor-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule constructor-declarator

		//
		// Constructor associated with the following production(s)
		// constructor-declarator -> identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

		//

		public constructor_declarator (identifier p_identifier, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, constructor_initializer_optional p_constructor_initializer_optional) : base ((uint) ProductionID._constructor_declarator_ID, (uint) production_kind.g_constructor_declarator_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_identifier = p_identifier;
			children[1] = m_lrb = p_token;
			children[2] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children[3] = m_rrb = p_token_1;
			children[4] = m_constructor_initializer_optional = p_constructor_initializer_optional;
		}

		public constructor_declarator () { }

		// Copy constructor

		public constructor_declarator (constructor_declarator p_constructor_declarator) : base (p_constructor_declarator.id, p_constructor_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_constructor_declarator.appInfo;
			switch ((production_kind) p_constructor_declarator.kind)
			{
				case production_kind.g_constructor_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_identifier = (p_constructor_declarator.m_identifier != null) ? new identifier (p_constructor_declarator.m_identifier) : null) != null) m_identifier.parent = this;
					if ((children [1] = m_lrb = (p_constructor_declarator.m_lrb != null) ? new SyntaxTreeToken (p_constructor_declarator.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_formal_parameter_list_optional = (p_constructor_declarator.m_formal_parameter_list_optional != null) ? new formal_parameter_list_optional (p_constructor_declarator.m_formal_parameter_list_optional) : null) != null) m_formal_parameter_list_optional.parent = this;
					if ((children [3] = m_rrb = (p_constructor_declarator.m_rrb != null) ? new SyntaxTreeToken (p_constructor_declarator.m_rrb) : null) != null) m_rrb.parent = this;
					if ((children [4] = m_constructor_initializer_optional = (p_constructor_declarator.m_constructor_initializer_optional != null) ? new constructor_initializer_optional (p_constructor_declarator.m_constructor_initializer_optional) : null) != null) m_constructor_initializer_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "constructor_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new constructor_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_identifier?.Dispose ();
			m_lrb?.Dispose ();
			m_formal_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_constructor_initializer_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule constructor-declarator

		// Content changing function(s) associated with production(s) of syntax rule constructor-declarator

		//
		// Content changing function associated with following production(s)
		// constructor-declarator -> identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

		//

		public void change(identifier p_identifier, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, constructor_initializer_optional p_constructor_initializer_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_constructor_declarator_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_identifier = p_identifier;
			children [1] = m_lrb = p_token;
			children [2] = m_formal_parameter_list_optional = p_formal_parameter_list_optional;
			children [3] = m_rrb = p_token_1;
			children [4] = m_constructor_initializer_optional = p_constructor_initializer_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule constructor-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_identifier != null) && m_identifier.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_formal_parameter_list_optional != null) && m_formal_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_constructor_initializer_optional != null) && m_constructor_initializer_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule constructor-declarator

		//
		// emit production tree node associated with any production of syntax rule constructor-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_constructor_declarator_1:
					// emit syntax tree node associated with production
					// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

					s += m_identifier.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_formal_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
					s += " ";
					s += m_constructor_initializer_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule constructor-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "constructor_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_constructor_declarator_1:
					// emit syntax tree node associated with production
					// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

					s += m_identifier.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_formal_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
					s += ' ';
					s += m_constructor_initializer_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule constructor-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			constructor_declarator.production_kind kind = (constructor_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case constructor_declarator.production_kind.g_constructor_declarator_1:
					// traverse syntax tree node associated with production
					// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

						m_identifier.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_formal_parameter_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
						m_constructor_initializer_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_identifier?.reparent (this);
			m_lrb?.reparent (this);
			m_formal_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_constructor_initializer_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule constructor-declarator
		//

		public void _init ()
		{
			m_identifier = null;
			m_lrb = null;
			m_formal_parameter_list_optional = null;
			m_rrb = null;
			m_constructor_initializer_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule constructor-declarator

		// counter of all nodes associated with syntax rule constructor-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule constructor-declarator
		[DataMember (Name = "m_identifier")] public identifier m_identifier { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_formal_parameter_list_optional")] public formal_parameter_list_optional m_formal_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_constructor_initializer_optional")] public constructor_initializer_optional m_constructor_initializer_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule constructor-declarator

		// delegate function (callback) prototype associated with syntax rule constructor-declarator
		public delegate bool constructor_declarator_Callback (SyntaxTreeCallbackReason reason, constructor_declarator.production_kind kind, constructor_declarator p_constructor_declarator);

		// event associated with syntax rule constructor-declarator
		public event constructor_declarator_Callback constructor_declarator_Event;

		// event trigger associated with syntax rule constructor-declarator
		public bool Raise_constructor_declarator_Event (SyntaxTreeCallbackReason reason, constructor_declarator.production_kind kind, constructor_declarator p_constructor_declarator)
		{
			bool? status = constructor_declarator_Event?.Invoke (reason, kind, p_constructor_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule constructor-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declarator
		//

		public void Traverse (constructor_declarator p_constructor_declarator)
		{
			if (p_constructor_declarator.isLocked())
				return;
			p_constructor_declarator.dolock();
			constructor_declarator.production_kind kind = (constructor_declarator.production_kind) p_constructor_declarator.kind;
			p_constructor_declarator.turn_reset ();
			if (Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_constructor_declarator))
			switch (kind)
			{
				case constructor_declarator.production_kind.g_constructor_declarator_1:
					// traverse syntax tree node associated with production
					// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

					if (Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declarator))
						Traverse (p_constructor_declarator.m_identifier);
					p_constructor_declarator.turn_inc ();
					if (Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declarator))
						Traverse (p_constructor_declarator.m_formal_parameter_list_optional);
					p_constructor_declarator.turn_inc ();
					if (Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declarator))
						Traverse (p_constructor_declarator.m_constructor_initializer_optional);
					p_constructor_declarator.turn_inc ();
					Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_constructor_declarator);
				break;
			}
			Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_constructor_declarator);
			p_constructor_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule constructor-declarator
		//

		public void TraverseCommon (constructor_declarator p_constructor_declarator)
		{
			constructor_declarator.production_kind kind = (constructor_declarator.production_kind) p_constructor_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_constructor_declarator))
			switch (kind)
			{
				case constructor_declarator.production_kind.g_constructor_declarator_1:
					// traverse syntax tree node associated with production
					// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

						TraverseCommon (p_constructor_declarator.m_identifier);
						TraverseCommon (p_constructor_declarator.m_lrb);
						TraverseCommon (p_constructor_declarator.m_formal_parameter_list_optional);
						TraverseCommon (p_constructor_declarator.m_rrb);
						TraverseCommon (p_constructor_declarator.m_constructor_initializer_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_constructor_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule constructor-declarator

		//
		// create syntax tree node associated with production
		// constructor-declarator: identifier '(' formal-parameter-list-optional ')' constructor-initializer-optional

		//

		public constructor_declarator constructor_declarator_1 (identifier p_identifier, SyntaxTreeToken p_token, formal_parameter_list_optional p_formal_parameter_list_optional, SyntaxTreeToken p_token_1, constructor_initializer_optional p_constructor_initializer_optional)
		{
			constructor_declarator p_constructor_declarator_ref = new constructor_declarator(p_identifier, p_token, p_formal_parameter_list_optional, p_token_1, p_constructor_initializer_optional);
			p_identifier.parent = p_constructor_declarator_ref;
			p_token.parent = p_constructor_declarator_ref;
			p_formal_parameter_list_optional.parent = p_constructor_declarator_ref;
			p_token_1.parent = p_constructor_declarator_ref;
			p_constructor_initializer_optional.parent = p_constructor_declarator_ref;
			Raise_constructor_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, constructor_declarator.production_kind.g_constructor_declarator_1, p_constructor_declarator_ref);
			return p_constructor_declarator_ref;
		}
		#endregion
	};
}
