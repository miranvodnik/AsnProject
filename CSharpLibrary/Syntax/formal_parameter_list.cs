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
	// class associated with syntax rule formal-parameter-list
	//

	[DataContract]
	public class	formal_parameter_list : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule formal-parameter-list
		public enum production_kind : ushort	// enumerated production(s) of syntax rule formal-parameter-list
		{
			g_formal_parameter_list_1 = 1,	// fixed-parameters

			g_formal_parameter_list_2 = 2,	// fixed-parameters ',' parameter-array

			g_formal_parameter_list_3 = 3,	// parameter-array

		};
		#endregion
		#region production markers associated with the syntax rule formal-parameter-list

		// markers associated with production: formal-parameter-list -> fixed-parameters

		public enum production_marker_1 : ushort
		{
			m_fixed_parameters,
			final
		};

		// markers associated with production: formal-parameter-list -> fixed-parameters ',' parameter-array

		public enum production_marker_2 : ushort
		{
			m_fixed_parameters,
			m_parameter_array,
			final
		};

		// markers associated with production: formal-parameter-list -> parameter-array

		public enum production_marker_3 : ushort
		{
			m_parameter_array,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule formal-parameter-list

		// Constructor declaration(s) associated with production(s) of syntax rule formal-parameter-list

		//
		// Constructor associated with the following production(s)
		// formal-parameter-list -> fixed-parameters

		//

		public formal_parameter_list (fixed_parameters p_fixed_parameters) : base ((uint) ProductionID._formal_parameter_list_ID, (uint) production_kind.g_formal_parameter_list_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_fixed_parameters = p_fixed_parameters;
		}

		//
		// Constructor associated with the following production(s)
		// formal-parameter-list -> fixed-parameters ',' parameter-array

		//

		public formal_parameter_list (fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, parameter_array p_parameter_array) : base ((uint) ProductionID._formal_parameter_list_ID, (uint) production_kind.g_formal_parameter_list_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_fixed_parameters = p_fixed_parameters;
			children[1] = m_comma = p_token;
			children[2] = m_parameter_array = p_parameter_array;
		}

		//
		// Constructor associated with the following production(s)
		// formal-parameter-list -> parameter-array

		//

		public formal_parameter_list (parameter_array p_parameter_array) : base ((uint) ProductionID._formal_parameter_list_ID, (uint) production_kind.g_formal_parameter_list_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_parameter_array = p_parameter_array;
		}

		public formal_parameter_list () { }

		// Copy constructor

		public formal_parameter_list (formal_parameter_list p_formal_parameter_list) : base (p_formal_parameter_list.id, p_formal_parameter_list.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_formal_parameter_list.appInfo;
			switch ((production_kind) p_formal_parameter_list.kind)
			{
				case production_kind.g_formal_parameter_list_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_fixed_parameters = (p_formal_parameter_list.m_fixed_parameters != null) ? new fixed_parameters (p_formal_parameter_list.m_fixed_parameters) : null) != null) m_fixed_parameters.parent = this;
					break;
				case production_kind.g_formal_parameter_list_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_fixed_parameters = (p_formal_parameter_list.m_fixed_parameters != null) ? new fixed_parameters (p_formal_parameter_list.m_fixed_parameters) : null) != null) m_fixed_parameters.parent = this;
					if ((children [1] = m_comma = (p_formal_parameter_list.m_comma != null) ? new SyntaxTreeToken (p_formal_parameter_list.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_parameter_array = (p_formal_parameter_list.m_parameter_array != null) ? new parameter_array (p_formal_parameter_list.m_parameter_array) : null) != null) m_parameter_array.parent = this;
					break;
				case production_kind.g_formal_parameter_list_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_parameter_array = (p_formal_parameter_list.m_parameter_array != null) ? new parameter_array (p_formal_parameter_list.m_parameter_array) : null) != null) m_parameter_array.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "formal_parameter_list" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new formal_parameter_list (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_fixed_parameters?.Dispose ();
			m_comma?.Dispose ();
			m_parameter_array?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule formal-parameter-list

		// Content changing function(s) associated with production(s) of syntax rule formal-parameter-list

		//
		// Content changing function associated with following production(s)
		// formal-parameter-list -> fixed-parameters

		//

		public void change(fixed_parameters p_fixed_parameters)
		{
			_init ();
			this.kind = (uint) production_kind.g_formal_parameter_list_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_fixed_parameters = p_fixed_parameters;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// formal-parameter-list -> fixed-parameters ',' parameter-array

		//

		public void change(fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, parameter_array p_parameter_array)
		{
			_init ();
			this.kind = (uint) production_kind.g_formal_parameter_list_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_fixed_parameters = p_fixed_parameters;
			children [1] = m_comma = p_token;
			children [2] = m_parameter_array = p_parameter_array;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// formal-parameter-list -> parameter-array

		//

		public void change(parameter_array p_parameter_array)
		{
			_init ();
			this.kind = (uint) production_kind.g_formal_parameter_list_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_parameter_array = p_parameter_array;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule formal-parameter-list
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_fixed_parameters != null) && m_fixed_parameters.checkInclusion (element) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				(m_parameter_array != null) && m_parameter_array.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule formal-parameter-list

		//
		// emit production tree node associated with any production of syntax rule formal-parameter-list
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_formal_parameter_list_1:
					// emit syntax tree node associated with production
					// formal-parameter-list: fixed-parameters

					s += m_fixed_parameters.Emit (depth - 1);
				break;
				case production_kind.g_formal_parameter_list_2:
					// emit syntax tree node associated with production
					// formal-parameter-list: fixed-parameters ',' parameter-array

					s += m_fixed_parameters.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_parameter_array.Emit (depth - 1);
				break;
				case production_kind.g_formal_parameter_list_3:
					// emit syntax tree node associated with production
					// formal-parameter-list: parameter-array

					s += m_parameter_array.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule formal-parameter-list
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "formal_parameter_list (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_formal_parameter_list_1:
					// emit syntax tree node associated with production
					// formal-parameter-list: fixed-parameters

					s += m_fixed_parameters.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_formal_parameter_list_2:
					// emit syntax tree node associated with production
					// formal-parameter-list: fixed-parameters ',' parameter-array

					s += m_fixed_parameters.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_parameter_array.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_formal_parameter_list_3:
					// emit syntax tree node associated with production
					// formal-parameter-list: parameter-array

					s += m_parameter_array.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule formal-parameter-list

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule formal-parameter-list with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			formal_parameter_list.production_kind kind = (formal_parameter_list.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case formal_parameter_list.production_kind.g_formal_parameter_list_1:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters

						m_fixed_parameters.Visit (visitor, appData);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_2:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters ',' parameter-array

						m_fixed_parameters.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_parameter_array.Visit (visitor, appData);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_3:
					// traverse syntax tree node associated with production
					// formal-parameter-list: parameter-array

						m_parameter_array.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_fixed_parameters?.reparent (this);
			m_comma?.reparent (this);
			m_parameter_array?.reparent (this);
		}

		//
		// initialize object associated with syntax rule formal-parameter-list
		//

		public void _init ()
		{
			m_fixed_parameters = null;
			m_comma = null;
			m_parameter_array = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule formal-parameter-list

		// counter of all nodes associated with syntax rule formal-parameter-list
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule formal-parameter-list
		[DataMember (Name = "m_fixed_parameters")] public fixed_parameters m_fixed_parameters { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_parameter_array")] public parameter_array m_parameter_array { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule formal-parameter-list

		// delegate function (callback) prototype associated with syntax rule formal-parameter-list
		public delegate bool formal_parameter_list_Callback (SyntaxTreeCallbackReason reason, formal_parameter_list.production_kind kind, formal_parameter_list p_formal_parameter_list);

		// event associated with syntax rule formal-parameter-list
		public event formal_parameter_list_Callback formal_parameter_list_Event;

		// event trigger associated with syntax rule formal-parameter-list
		public bool Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason reason, formal_parameter_list.production_kind kind, formal_parameter_list p_formal_parameter_list)
		{
			bool? status = formal_parameter_list_Event?.Invoke (reason, kind, p_formal_parameter_list);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule formal-parameter-list
		//
		// traverse syntax tree node associated with any production of syntax rule formal-parameter-list
		//

		public void Traverse (formal_parameter_list p_formal_parameter_list)
		{
			if (p_formal_parameter_list.isLocked())
				return;
			p_formal_parameter_list.dolock();
			formal_parameter_list.production_kind kind = (formal_parameter_list.production_kind) p_formal_parameter_list.kind;
			p_formal_parameter_list.turn_reset ();
			if (Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_formal_parameter_list))
			switch (kind)
			{
				case formal_parameter_list.production_kind.g_formal_parameter_list_1:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters

					if (Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list))
						Traverse (p_formal_parameter_list.m_fixed_parameters);
					p_formal_parameter_list.turn_inc ();
					Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_2:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters ',' parameter-array

					if (Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list))
						Traverse (p_formal_parameter_list.m_fixed_parameters);
					p_formal_parameter_list.turn_inc ();
					if (Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list))
						Traverse (p_formal_parameter_list.m_parameter_array);
					p_formal_parameter_list.turn_inc ();
					Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_3:
					// traverse syntax tree node associated with production
					// formal-parameter-list: parameter-array

					if (Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list))
						Traverse (p_formal_parameter_list.m_parameter_array);
					p_formal_parameter_list.turn_inc ();
					Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_formal_parameter_list);
				break;
			}
			Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_formal_parameter_list);
			p_formal_parameter_list.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule formal-parameter-list
		//

		public void TraverseCommon (formal_parameter_list p_formal_parameter_list)
		{
			formal_parameter_list.production_kind kind = (formal_parameter_list.production_kind) p_formal_parameter_list.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_formal_parameter_list))
			switch (kind)
			{
				case formal_parameter_list.production_kind.g_formal_parameter_list_1:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters

						TraverseCommon (p_formal_parameter_list.m_fixed_parameters);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_2:
					// traverse syntax tree node associated with production
					// formal-parameter-list: fixed-parameters ',' parameter-array

						TraverseCommon (p_formal_parameter_list.m_fixed_parameters);
						TraverseCommon (p_formal_parameter_list.m_comma);
						TraverseCommon (p_formal_parameter_list.m_parameter_array);
				break;
				case formal_parameter_list.production_kind.g_formal_parameter_list_3:
					// traverse syntax tree node associated with production
					// formal-parameter-list: parameter-array

						TraverseCommon (p_formal_parameter_list.m_parameter_array);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_formal_parameter_list);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule formal-parameter-list

		//
		// create syntax tree node associated with production
		// formal-parameter-list: fixed-parameters

		//

		public formal_parameter_list formal_parameter_list_1 (fixed_parameters p_fixed_parameters)
		{
			formal_parameter_list p_formal_parameter_list_ref = new formal_parameter_list(p_fixed_parameters);
			p_fixed_parameters.parent = p_formal_parameter_list_ref;
			Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, formal_parameter_list.production_kind.g_formal_parameter_list_1, p_formal_parameter_list_ref);
			return p_formal_parameter_list_ref;
		}

		//
		// create syntax tree node associated with production
		// formal-parameter-list: fixed-parameters ',' parameter-array

		//

		public formal_parameter_list formal_parameter_list_2 (fixed_parameters p_fixed_parameters, SyntaxTreeToken p_token, parameter_array p_parameter_array)
		{
			formal_parameter_list p_formal_parameter_list_ref = new formal_parameter_list(p_fixed_parameters, p_token, p_parameter_array);
			p_fixed_parameters.parent = p_formal_parameter_list_ref;
			p_token.parent = p_formal_parameter_list_ref;
			p_parameter_array.parent = p_formal_parameter_list_ref;
			Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, formal_parameter_list.production_kind.g_formal_parameter_list_2, p_formal_parameter_list_ref);
			return p_formal_parameter_list_ref;
		}

		//
		// create syntax tree node associated with production
		// formal-parameter-list: parameter-array

		//

		public formal_parameter_list formal_parameter_list_3 (parameter_array p_parameter_array)
		{
			formal_parameter_list p_formal_parameter_list_ref = new formal_parameter_list(p_parameter_array);
			p_parameter_array.parent = p_formal_parameter_list_ref;
			Raise_formal_parameter_list_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, formal_parameter_list.production_kind.g_formal_parameter_list_3, p_formal_parameter_list_ref);
			return p_formal_parameter_list_ref;
		}
		#endregion
	};
}
